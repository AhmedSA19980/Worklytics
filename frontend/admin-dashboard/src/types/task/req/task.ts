export type TaskReq = {
  name: string;
  descripition: string;
  startTime: Date;
  completedAt: Date;
  urgency: string;
  departments: string[];
  users: object[];
};
