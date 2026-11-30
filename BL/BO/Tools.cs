using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BL.BO
{
    internal static class Tools
    {
       // public override string ToString() => this.ToStringProperty();
        public static string ToStringProperty<T>(this T o)
        {
            if(o == null)
                return "null";
            string str = "";
            Type t = o.GetType();
            foreach (PropertyInfo prop in t.GetProperties())
            {
                if(prop.GetValue(o) is IEnumerable<object> enumerable && !(prop.GetValue(o) is string))
                {
                    str += $"{prop.Name} : [\n";
                    foreach (var item in enumerable)
                    {
                        str += $"  {item.ToStringProperty()}\n";
                    }
                    str += "]\n";
                }
                else
                    str += $"{prop.Name} : {prop.GetValue(o)}\n";
            }
            return str;
        }

    }
}
