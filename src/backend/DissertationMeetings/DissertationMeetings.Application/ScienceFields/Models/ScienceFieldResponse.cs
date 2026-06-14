using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DissertationMeetings.Application.ScienceFields.Models;

public record ScienceFieldResponse(
    Guid Id,
    string Cipher,
    string Name,
    IEnumerable<ScientificSpecialitiesGroupResponse> ScientificSpecialitiesGroups,
    DateTime CreatedOnUtc,
    bool Irrelevant);
