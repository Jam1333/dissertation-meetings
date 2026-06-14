"use server"

import { getTranscriptJobAudioFile } from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadTranscriptJobAudioAction = async (id: string) => {
    let file: Blob;

    try {
        file = await getTranscriptJobAudioFile(id);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    return file;
}