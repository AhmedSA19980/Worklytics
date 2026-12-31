using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Global
{
    public class TransactionScoreType
    {

        public enum ScoreTransactionType
        {
            Default = 0,
            TaskReward = 1,
            Bonus = 2,
            Penalty = 3,
            Correction = 4,
            Reversal = 5
        }
    }
}
