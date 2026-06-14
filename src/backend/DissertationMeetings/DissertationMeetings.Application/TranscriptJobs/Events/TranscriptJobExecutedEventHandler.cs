using DissertationMeetings.Application.Abstractions.AI;
using DissertationMeetings.Application.Abstractions.AI.Extensions;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Abstractions.Messaging;
using DissertationMeetings.Application.Abstractions.Transcripts;
using DissertationMeetings.Application.Applicants.Mappings;
using DissertationMeetings.Application.DissertationMeetings.Mappings;
using DissertationMeetings.Application.MeetingMembers.Mappings;
using DissertationMeetings.Application.TranscriptJobs.Mappings;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Microsoft.Extensions.DependencyInjection;

namespace DissertationMeetings.Application.TranscriptJobs.Events;

internal sealed class TranscriptJobExecutedEventHandler(
    IServiceScopeFactory serviceScopeFactory) : IEventHandler<TranscriptJobExecutedEvent>
{
    public async ValueTask Handle(TranscriptJobExecutedEvent @event, CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();

        // Repositories
        var transcriptJobRepository = scope.ServiceProvider.GetRequiredService<ITranscriptJobRepository>();
        var dissertationMeetingRepository = scope.ServiceProvider.GetRequiredService<IDissertationMeetingRepository>();
        var applicantRepository = scope.ServiceProvider.GetRequiredService<IApplicantRepository>();
        var meetingMemberRepository = scope.ServiceProvider.GetRequiredService<IMeetingMemberRepository>();

        // AI pipeline services
        var transcriptBuilder = scope.ServiceProvider.GetRequiredService<ITranscriptBuilder>();
        var textUpgrader = scope.ServiceProvider.GetRequiredService<ITextUpgrader>();
        var speakerAssigner = scope.ServiceProvider.GetRequiredService<ISpeakerAssigner>();

        // Renderer service
        var transcriptRenderer = scope.ServiceProvider.GetRequiredService<ITranscriptRenderer>();

        TranscriptJob? transcriptJob = null;

        try
        {
            // Data preparation
            transcriptJob = await transcriptJobRepository.GetByIdAsync(@event.TranscriptJobId, includeAudio: true);

            if (transcriptJob is null)
            {
                throw TranscriptJobErrors.NotFound(@event.TranscriptJobId).ToException();
            }

            DissertationMeeting? dissertationMeeting = await dissertationMeetingRepository.GetByIdAsync(transcriptJob.DissertationMeetingId);

            if (dissertationMeeting is null)
            {
                throw DissertationMeetingErrors.NotFound(transcriptJob.DissertationMeetingId).ToException();
            }

            Applicant? applicant = null;

            if (dissertationMeeting.ApplicantId is not null)
            {
                applicant = await applicantRepository.GetByIdAsync(
                    dissertationMeeting.ApplicantId.Value, 
                    includeVoiceSamples: true);
            }

            int meetingMembersCount = await meetingMemberRepository.GetCountAsync(
                dissertationMeeting.Id, 
                ignoreIrrelevant: true);

            IEnumerable<MeetingMember> meetingMembers = (await meetingMemberRepository.GetAllAsync(
                1, 
                meetingMembersCount, 
                dissertationMeeting.Id,
                includeVoiceSample: true,
                ignoreIrrelevant: true));

            dissertationMeeting.MeetingMembers = meetingMembers;

            // Gathering voice samples
            List<FileResponse> voiceSamples = [];

            IEnumerable<FileResponse> meetingMembersVoiceSamples = meetingMembers
                .Where(mm => mm.ParticipationStatus != ParticipationStatus.Inactive)
                .SelectMany(mm => mm.MapToVoiceSampleFileResponses());

            voiceSamples.AddRange(meetingMembersVoiceSamples);

            if (applicant is not null)
            {
                voiceSamples.AddRange(applicant.MapToFileResponses());
            }

            // Speakers mapping
            IEnumerable<Speaker> speakers = meetingMembers.Select(amm => amm.MapToSpeaker());

            // Step 1. Build transcript
            var segments = await transcriptBuilder.GetSegmentsAsync(
                transcriptJob.MapToAudioFileResponse(),
                voiceSamples,
                meetingMembers.Count(),
                meetingMembersCount);

            // Step 2. Upgrade text
            if (transcriptJob.WithTextUpgrade)
            {
                segments = await textUpgrader.UpgradeTextAsync(
                    segments,
                    speakers);
            }

            // Step 3. LLM speaker assignation
            if (transcriptJob.WithSpeakerAssignation)
            {
                segments = await speakerAssigner.AssignSpeakers(
                    segments,
                    speakers);
            }

            // Step 4. Render transcript document
            var transcriptData = new TranscriptData(
                segments.Select(s => s.MapToTranscriptSegment()),
                dissertationMeeting.MapToResponse());

            FileResponse transcriptDocument = await transcriptRenderer.RenderTranscriptAsync(
                transcriptData);

            FileResponse transcriptDebugDocument = await transcriptRenderer.RenderTranscriptDebugAsync(
                transcriptData);

            // Step 5. Save document
            transcriptJob.ProvideTranscript(
                transcriptDocument.FileName,
                transcriptDocument.FileContent,
                transcriptDebugDocument.FileName,
                transcriptDebugDocument.FileContent);

            await transcriptJobRepository.UpdateAsync(transcriptJob);
        }
        catch (Exception ex)
        {
            // Provide error on failure
            if (transcriptJob is not null)
            {
                transcriptJob.ProvideError(ex.Message);
                await transcriptJobRepository.UpdateAsync(transcriptJob);
            }

            throw;
        }
    }
}
