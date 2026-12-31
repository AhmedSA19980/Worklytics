export type TaskRes = {
  id: number;
  name: string;
  descripition: string;
  startTime: Date;
  completedAt: Date;
  urgency: string;
  departments: string[];
  users: object[];
};
