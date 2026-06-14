import { Entity } from "@/shared";

export interface Expert extends Entity {
    name: string;
    surname: string;
    patronymic: string;
    fullName: string;
    degree?: string;
    phoneNumber?: string;
    address?: string;
}