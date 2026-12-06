export interface UserSummary {
  id: string;
  username: string;
  displayName: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: UserSummary;
}

export interface UserProfile extends UserSummary {
  bio: string;
  createdAt: string;
  followersCount: number;
  followingCount: number;
  isFollowedByMe: boolean;
  isMe: boolean;
}

export interface Tweet {
  id: string;
  authorId: string;
  authorUsername: string;
  authorDisplayName: string;
  content: string;
  createdAt: string;
  likeCount: number;
  likedByMe: boolean;
}

export interface CursorPage<T> {
  items: T[];
  nextCursor: string | null;
}

/** RFC 7807 problem details returned by the API on errors. */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export const TWEET_MAX_LENGTH = 280;
