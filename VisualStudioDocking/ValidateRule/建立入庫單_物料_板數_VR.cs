using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.ValidateRule
{
    public class 建立入庫單_物料_板數_VR : ValidationRule
    {
        public string 單號 { get; set; }
        public int 序號 { get; set; } 

        /// <summary>
        /// Checks if the string is valied
        /// </summary>
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            int ivalue = 0; 
            if (int.TryParse(value.ToString(), out ivalue) == false) return  new ValidationResult(false, "The string is integer"); ; 
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL); 
            
            int 該物料下總板數 = db.StockInListPallets.Where(s=>s.單號.Equals(單號) && s.序號 == 序號).Count();  
            int 該物料下未處理板數 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.狀態.Equals(未處理)).Count();
            int 該物料下已處理板數 = 該物料下總板數 - 該物料下未處理板數;

            if (該物料下已處理板數 > 0)
            {
                if (ivalue < 該物料下總板數)
                    return new ValidationResult(false, "該物料已處理, 板數不可小於總板數[" + 該物料下總板數 + "]"); 
                else
                    return new ValidationResult(true, null);
            } else
            {
                return new ValidationResult(true, null);
            }
            

            //if (ivalue >= 該物料下總板數)
            //    return new ValidationResult(true, null);
            //return new ValidationResult(false, "該物料已處理" + ivalue + "板, 板數不可小於此數字");
        }
    }
}
