import { StatCard as statCardProp } from "@/types/startcards";
import { BarChart3, Database, Icon } from "lucide-react";

const icons = [
  {
   icon: BarChart3,
}
]
export const StatCard = ({ title, value, change ,icon }: statCardProp) => {

  return (
    <div className="rounded-xl bg-white p-6 shadow-sm">
      <div className="flex items-center justify-between">
        <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300">
        {icon}
        </div>
        <span className="text-xs  font-semibold tracking-[0.2em] text-slate-400">
         
            {" "}
            {title}
    
        </span>
      </div>

      <div className="mt-4 flex items-end gap-3">
        <h2 className="mt-2 text-3xl  font-bold">{value}</h2>
        <span className="mb-1 flex items-center gap-1 text-sm font-medium text-emerald-400">
          ↗ {change}
        </span>
      </div>
      
    </div>
  );
};
