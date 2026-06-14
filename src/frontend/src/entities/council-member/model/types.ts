import { CouncilMemberRole } from "@/entities/council-member-role";
import { Expert } from "@/entities/expert";
import { Entity } from "@/shared";

export interface CouncilMember extends Entity {
  expertId: string;
  expert: Expert;
  councilId: string;
  councilMemberRoleId: string;
  councilMemberRole: CouncilMemberRole;
}
