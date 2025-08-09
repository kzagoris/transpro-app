using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Transpro
{
    public class MoveThumb : Thumb
    {
        private RotateTransform rotateTransform;
        private ContentControl designerItem;
        private DebounceDispatcher debounceDispatcher = new DebounceDispatcher();

        public MoveThumb()
        {
            DragStarted += new DragStartedEventHandler(this.MoveThumb_DragStarted);
            DragDelta += new DragDeltaEventHandler(this.MoveThumb_DragDelta);
        }

        private void MoveThumb_DragStarted(object sender, DragStartedEventArgs e)
        {
            this.designerItem = DataContext as ContentControl;

            if (this.designerItem != null)
            {
                this.rotateTransform = this.designerItem.RenderTransform as RotateTransform;
            }
        }

        private void MoveThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (this.designerItem != null)
            {
                Point dragDelta = new Point(e.HorizontalChange, e.VerticalChange);

                if (this.rotateTransform != null)
                {
                    dragDelta = this.rotateTransform.Transform(dragDelta);
                }

                Canvas.SetLeft(this.designerItem, Canvas.GetLeft(this.designerItem) + dragDelta.X);
                Canvas.SetTop(this.designerItem, Canvas.GetTop(this.designerItem) + dragDelta.Y);

                if (this.designerItem.Tag == null) return;
                var newRect = new System.Drawing.Rectangle(
                         (int)Canvas.GetLeft(designerItem), (int)Canvas.GetTop(designerItem), (int)designerItem.Width, (int)designerItem.Height);

                debounceDispatcher.Debounce(100, (p) =>
                {
                    if (newRect.X < 0) newRect.X = 0;
                    if (newRect.Y < 0) newRect.Y = 0;
                    if (newRect.X + (int)designerItem.Width > MainWindow.CurrentState.CurrentBinarizationImage.Width)
                        newRect.X = MainWindow.CurrentState.CurrentBinarizationImage.Width - (int)designerItem.Width;
                    if (newRect.Y + (int)designerItem.Height > MainWindow.CurrentState.CurrentBinarizationImage.Height)
                        newRect.Y = MainWindow.CurrentState.CurrentBinarizationImage.Height - (int)designerItem.Height;
                    if (newRect.Right >= MainWindow.CurrentState.CurrentBinarizationImage.Width)
                        newRect.Width = MainWindow.CurrentState.CurrentBinarizationImage.Width - newRect.X;
                    if (newRect.Bottom >= MainWindow.CurrentState.CurrentBinarizationImage.Height)
                        newRect.Height = MainWindow.CurrentState.CurrentBinarizationImage.Height - newRect.Y;
                    if (newRect.Width < 0)
                    {
                        newRect.Width = (int)designerItem.Width;
                        newRect.X = MainWindow.CurrentState.CurrentBinarizationImage.Width - (int)designerItem.Width;
                    }

                    if (MainWindow.CurrentMainWindowModel.IsStagedSegmentation)
                    {
                        Segmentation.XYCut.SetStaggedNewRect((int)this.designerItem.Tag, newRect, Models.RectangleAction.Move
                         );
                    }
                    else
                    {

                        MainWindow.CurrentState.SetNewRect((int)this.designerItem.Tag, newRect, Models.RectangleAction.Move
                        );
                    }
                }
                );
            }
        }
    }
}
