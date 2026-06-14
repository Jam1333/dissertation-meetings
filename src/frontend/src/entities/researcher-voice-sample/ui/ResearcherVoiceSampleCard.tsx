"use client";

import { ResearcherVoiceSample } from "../model/types";
import { ReactNode } from "react";
import { base64ToFileString, BaseCard, CardRow } from "@/shared";
import {
  AudioFileOutlined,
  FileDownload,
  VoiceChat,
} from "@mui/icons-material";

interface ResearcherVoiceSampleCardProps {
  researcherVoiceSample: ResearcherVoiceSample;
  children?: ReactNode;
}

export const ResearcherVoiceSampleCard = ({
  researcherVoiceSample,
  children,
}: ResearcherVoiceSampleCardProps) => {
  return (
    <>
      <BaseCard
        avatar={<VoiceChat fontSize="large" />}
        title="Пример голоса исследователя"
        features={children}
        entity={researcherVoiceSample}
      >
        {/* File Name Row */}
        <CardRow
          title="Название файла"
          value={researcherVoiceSample.fileName}
          avatar={<FileDownload />}
          isIndex
        />
        {/* File Row */}
        <CardRow
          title="Файл"
          value={
            <audio
              src={base64ToFileString(
                researcherVoiceSample.fileContent,
                researcherVoiceSample.fileName,
              )}
              controls
              style={{ minWidth: "215px", width: "100%", maxWidth: "325px" }}
            />
          }
          avatar={<AudioFileOutlined />}
        />
      </BaseCard>
    </>
  );
};
