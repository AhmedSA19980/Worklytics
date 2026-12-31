export type LoginRes = {
  user?: {
    id: string;
    username: string;
    roles?: string[];
  } | null;
};
