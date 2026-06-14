import { Entity } from "@/shared";

export interface Researcher extends Entity {
    name: string;
    surname: string;
    patronymic: string;
    fullName: string;
    phoneNumber?: string;
    address?: string;
}