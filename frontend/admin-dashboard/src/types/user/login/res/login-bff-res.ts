export type LoginResponse = {
  accessToken: string;
  refreshToken: string;
  user?: {
    id: string;
    username: string;
    roles?: string[];
  };
};