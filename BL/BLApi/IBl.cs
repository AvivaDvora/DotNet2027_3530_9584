using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DalApi;

namespace BL.BLApi
{
    public interface IBl
    {

        public IAnswer Answer { get; }
        public IQuestion Question { get; }
        public IStudent Student { get; }
        public IQuestionForStudent IQuestionForStudent { get; }
        public ITest Test { get; }

    }
}
