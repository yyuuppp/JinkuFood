using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{
    public class ToolAssembly
    {
        public static IEnumerable<String> GetClasses(string nameSpace)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            return asm.GetTypes()
                .Where(type => type.Namespace == nameSpace)
                .Select(type => type.Name);


        }

        public static Type GetAssemblyType(string nameSpace, string myClassName)
        {
            return Type.GetType(nameSpace + "." + myClassName);
        }
    }
}
