import { Entity } from "@/shared";

export interface Council extends Entity {
    cipher: string,
    name: string,
    address: string
}