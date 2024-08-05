using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using System.Windows.Interactivity;

namespace VisualStudioDocking.Model
{
    // 新增 EventCommandAction 類別來補強 WPF 沒有內建方法傳遞事件參數的問題
    public class EventCommandAction : TriggerAction<DependencyObject>
    {
        // 用 Command 相依屬性來儲存要綁定的命令
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        // 要註冊之相依性屬性的名稱 (String)
        // 屬性的類型 (Type)
        // 正在註冊相依性屬性的擁有者類型 (Type)
        // 相依性屬性的屬性中繼資料 (PropertyMetadata)
        public static readonly
            DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command),
                                        typeof(ICommand),
                                        typeof(EventCommandAction),
                                        null);

        // 改寫Invoke()，讓傳入的parameter傳遞給Command.CanExecute()與Command.Execute()
        protected override void Invoke(object parameter)
        {
            if (Command != null && Command.CanExecute(parameter))
                Command.Execute(parameter);
        }
    }
}
