"use server"

import { getResearcherVoiceSampleFile } from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadResearcherVoiceSampleFileAction = async (id: string) => {
    let file: Blob;

    try {
        file = await getResearcherVoiceSampleFile(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    return file;
}