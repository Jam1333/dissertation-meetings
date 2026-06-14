"use server"

import { createDissertationMeetingDocument, CreateDissertationMeetingDocumentRequest } from "@/entities";
import { errorToProblemDetails, ProblemDetails } from "@/shared";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";

export const createDissertationMeetingDocumentAction = async (prevState: ProblemDetails | null, formData: FormData) => {
    const request: CreateDissertationMeetingDocumentRequest = {
        documentName: formData.get("document-name") as string,
        file: formData.get("file") as Blob,
        dissertationMeetingId: formData.get("dissertation-meeting-id") as string,
    }

    let id: string;

    try {
        id = await createDissertationMeetingDocument(request);
    } catch (error) {
        return errorToProblemDetails(error);
    }

    revalidatePath(`/dissertation-meeting-documents?dissertationMeetingId=${request.dissertationMeetingId}`);
    revalidatePath(`/dissertation-meeting-documents/${id}`);

    redirect(`/dissertation-meeting-documents/${id}`);
}