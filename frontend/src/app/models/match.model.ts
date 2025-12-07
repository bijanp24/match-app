export enum MatchStatus {
  Pending = 0,
  Active = 1,
  Accepted = 2,
  Rejected = 3,
  Expired = 4
}

export enum ParticipantStatus {
  Pending = 0,
  Accepted = 1,
  Rejected = 2
}

export interface MatchParticipant {
  id: string;
  userId: string;
  userName: string;
  status: ParticipantStatus;
  respondedAt?: string;
}

export interface Match {
  id: string;
  title: string;
  description?: string;
  status: MatchStatus;
  matchedAt?: string;
  compatibilityScore?: number;
  createdAt: string;
  participants: MatchParticipant[];
}

export interface CreateMatchDto {
  title: string;
  description?: string;
  participantUserIds: string[];
}

export interface UpdateMatchDto {
  title?: string;
  description?: string;
  status?: MatchStatus;
  compatibilityScore?: number;
}
