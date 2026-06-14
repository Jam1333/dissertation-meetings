"use client";

import { jobStatusRU, TranscriptJob } from "../model/types";
import { ReactNode } from "react";
import { BaseCard, CardRow } from "@/shared";
import {
  BookOnline,
  ErrorOutline,
  FileDownload,
  GroupSharp,
  SatelliteAltTwoTone,
  TextSnippetTwoTone,
} from "@mui/icons-material";

interface TranscriptJobCardProps {
  transcriptJob: TranscriptJob;
  children?: ReactNode;
}

export const TranscriptJobCard = ({
  transcriptJob,
  children,
}: TranscriptJobCardProps) => {
  return (
    <>
      <BaseCard
        avatar={<BookOnline fontSize="large" />}
        title="Стенограмма"
        features={children}
        entity={transcriptJob}
      >
        {/* Audio File Row */}
        <CardRow
          title="Аудиофайл"
          value={transcriptJob.audioFileName}
          avatar={<FileDownload />}
          isIndex
        />
        {/* With Text Upgrade Row */}
        <CardRow
          title="С улучшением текста?"
          value={transcriptJob.withTextUpgrade ? "Да" : "Нет"}
          avatar={<TextSnippetTwoTone />}
        />
        {/* With Speaker Assignation Upgrade Row */}
        <CardRow
          title="С анализом спикеров от LLM?"
          value={transcriptJob.withSpeakerAssignation ? "Да" : "Нет"}
          avatar={<GroupSharp />}
        />
        {/* Status Row */}
        <CardRow
          title="Статус"
          value={jobStatusRU[transcriptJob.status]}
          avatar={<SatelliteAltTwoTone />}
        />
        {/* Error Row */}
        {transcriptJob.errorMessage && (
          <CardRow
            title="Сообщение об ошибке"
            value={transcriptJob.errorMessage}
            avatar={<ErrorOutline />}
          />
        )}
      </BaseCard>
    </>
  );
};
