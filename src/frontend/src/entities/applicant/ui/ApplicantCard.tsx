"use client";

import { Applicant } from "../model/types";
import { ReactNode } from "react";
import { BaseCard, CardRow } from "@/shared";
import { WorkHistory, Person4TwoTone, Book } from "@mui/icons-material";

interface ApplicantCardProps {
  applicant: Applicant;
  children?: ReactNode;
}

export const ApplicantCard = ({ applicant, children }: ApplicantCardProps) => {
  return (
    <>
      <BaseCard
        avatar={<WorkHistory fontSize="large" />}
        title="Соискатель"
        features={children}
        entity={applicant}
      >
        {/* Researcher Row */}
        <CardRow
          title="Исследователь"
          value={applicant.researcher.fullName}
          avatar={<Person4TwoTone />}
        />
        {/* Degree Row */}
        <CardRow
          title="Научная степень"
          value={applicant.degree}
          avatar={<Book />}
        />
      </BaseCard>
    </>
  );
};
