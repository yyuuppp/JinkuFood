using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Interactivity;
using System.Windows.Media;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Behaviors
{
    
    public class SaveGridSplitterPositionBehavior : Behavior<GridSplitter>
    {
        public static readonly DependencyProperty SettingProperty = DependencyProperty.RegisterAttached(nameof(SettingName), typeof(string), typeof(SaveGridSplitterPositionBehavior));
        public string SettingName
        {
            get
            {
                return (string)GetValue(SettingProperty);
            }
            set
            {
                SetValue(SettingProperty, value);
            }
        }

        protected override void OnAttached()
        {            
            //Save the Values when a column i reordered.
           

            AssociatedObject.DragCompleted += (sender, e) =>
            {
                var gridSplitter = (sender as GridSplitter);

                DependencyObject grid = VisualTreeHelper.GetParent(gridSplitter);

                if (grid is Grid)
                {
                    RowDefinitionCollection col = ((Grid)grid).RowDefinitions;
                     
                    String msg = ""; 
                    foreach (RowDefinition rowDef in col)
                    {
                         
                       //var clonedJson = JsonConvert.SerializeObject(rowDef.Height.Value);
                        msg += rowDef.Height.Value.ToString() + ","; 
                    }
                    
                    ToolsShared.WTRegedit(SettingName, msg);
                }
            };
        }
    }
}
