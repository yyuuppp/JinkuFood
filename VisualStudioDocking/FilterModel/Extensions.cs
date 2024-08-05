using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows;

namespace VisualStudioDocking.FilterModel
{
    public static class Extensions
    {
        public static bool TryFindVisualChildElement<TChild>(this DependencyObject parent, out TChild resultElement)
          where TChild : DependencyObject
        {
            resultElement = null;

            if (parent is Popup popup)
            {
                parent = popup.Child;
                if (parent == null)
                {
                    return false;
                }
            }

            for (var childIndex = 0; childIndex < VisualTreeHelper.GetChildrenCount(parent); childIndex++)
            {
                DependencyObject childElement = VisualTreeHelper.GetChild(parent, childIndex);
                if (childElement is TChild child)
                {
                    resultElement = child;
                    return true;
                }

                if (childElement.TryFindVisualChildElement(out resultElement))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
