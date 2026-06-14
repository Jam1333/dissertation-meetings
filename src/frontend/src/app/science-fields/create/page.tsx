import { CreateScienceFieldForm } from "@/features";
import { Metadata } from "next/types";

export const metadata: Metadata = {
  title: "Создать область науки",
  description: "Dissertation meetings application's science field creation",
};

export default function CreateScienceField() {
  return (
    <>
      <CreateScienceFieldForm />
    </>
  );
}
