using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BespokeFusion;
using Newtonsoft.Json;

namespace VisualStudioDocking.Model
{
    class MyClone
    {
        public static T Clone<T>(T a)
        {
            var clonedJson = JsonConvert.SerializeObject(a);
            return JsonConvert.DeserializeObject<T>(clonedJson);
        }

        public static void CloneDifferentClass(Object src1, Object trg2)
        {
            try
            {
                if (src1 == null) return;
                if (trg2 == null) return;
                foreach (System.Reflection.PropertyInfo propertyInfo1 in src1.GetType().GetProperties())
                {
                    // do stuff here
                    foreach (System.Reflection.PropertyInfo propertyInfo2 in trg2.GetType().GetProperties())
                    {
                        if (propertyInfo1.Name.Equals(propertyInfo2.Name) && !propertyInfo1.Name.Equals("ID"))
                        {
                            propertyInfo2.SetValue(trg2, propertyInfo1.GetValue(src1));
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);                
                throw ex; 
            }

        }
    }
}
