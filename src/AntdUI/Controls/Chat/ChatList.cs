// COPYRIGHT (C) Tom. ALL RIGHTS RESERVED.
// THE AntdUI PROJECT IS AN WINFORM LIBRARY LICENSED UNDER THE Apache-2.0 License.
// LICENSED UNDER THE Apache License, VERSION 2.0 (THE "License")
// YOU MAY NOT USE THIS FILE EXCEPT IN COMPLIANCE WITH THE License.
// YOU MAY OBTAIN A COPY OF THE LICENSE AT
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// UNLESS REQUIRED BY APPLICABLE LAW OR AGREED TO IN WRITING, SOFTWARE
// DISTRIBUTED UNDER THE LICENSE IS DISTRIBUTED ON AN "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, EITHER EXPRESS OR IMPLIED.
// SEE THE LICENSE FOR THE SPECIFIC LANGUAGE GOVERNING PERMISSIONS AND
// LIMITATIONS UNDER THE License.
// GITCODE: https://gitcode.com/AntdUI/AntdUI
// GITEE: https://gitee.com/AntdUI/AntdUI
// GITHUB: https://github.com/AntdUI/AntdUI
// CSDN: https://blog.csdn.net/v_132
// QQ: 17379620

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;





namespace AntdUI.Chat
{
    /// <summary>
    /// ChatList 气泡聊天列表
    /// </summary>
    /// <remarks>气泡聊天列表。</remarks>
    [Description("ChatList 气泡聊天列表")]
    [ToolboxItem(true)]
    public class ChatList : IControl
    {
        #region 属性

        ChatItemCollection? items;
        /// <summary>
        /// 数据集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("数据集合"), Category("数据")]
        public ChatItemCollection Items
        {
            get
            {
                items ??= new ChatItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        [Description("Emoji字体"), Category("外观"), DefaultValue("Segoe UI Emoji")]
        public string EmojiFont { get; set; } = "Segoe UI Emoji";

        /// <summary>
        /// 滚动条
        /// </summary>
        [Browsable(false)]
        public ScrollBar ScrollBar;

        #region 主题

        /// <summary>
        /// 选中颜色
        /// </summary>
        [Description("选中颜色"), Category("外观"), DefaultValue(typeof(Color), "60, 96, 165, 250")]
        public Color SelectionColor = Color.FromArgb(60, 96, 165, 250);

        /// <summary>
        /// 选中颜色(我)
        /// </summary>
        [Description("选中颜色(我)"), Category("外观"), DefaultValue(typeof(Color), "96, 165, 250")]
        public Color SelectionColorMe = Color.FromArgb(96, 165, 250);

        /// <summary>
        /// 气泡文本颜色(对方)
        /// </summary>
        [Description("气泡文本颜色(对方)"), Category("外观"), DefaultValue(null)]
        public Color? ForeBubble { get; set; }

        /// <summary>
        /// 气泡背景色(对方)
        /// </summary>
        [Description("气泡背景色(对方)"), Category("外观"), DefaultValue(null)]
        public Color? BackBubble { get; set; }

        /// <summary>
        /// 气泡激活背景色(对方)
        /// </summary>
        [Description("气泡激活背景色(对方)"), Category("外观"), DefaultValue(null)]
        public Color? BackActiveBubble { get; set; }

        /// <summary>
        /// 气泡文本颜色(我)
        /// </summary>
        [Description("气泡文本颜色(我)"), Category("外观"), DefaultValue(null)]
        public Color? ForeBubbleMe { get; set; }

        /// <summary>
        /// 气泡背景色(我)
        /// </summary>
        [Description("气泡背景色(我)"), Category("外观"), DefaultValue(null)]
        public Color? BackBubbleMe { get; set; }

        /// <summary>
        /// 气泡激活背景色(我)
        /// </summary>
        [Description("气泡激活背景色(我)"), Category("外观"), DefaultValue(null)]
        public Color? BackActiveBubbleMe { get; set; }

        #endregion

        /// <summary>
        /// 隐藏图标
        /// </summary>
        [Description("隐藏图标"), Category("外观"), DefaultValue(false)]
        public bool IconLess { get; set; }

        /// <summary>
        /// 每项之间的间隙
        /// </summary>
        [Description("每项之间的间隙"), Category("外观"), DefaultValue(0)]
        public int ItemGap { get; set; }

        /// <summary>
        /// 气泡间隙
        /// </summary>
        [Description("气泡间隙"), Category("外观"), DefaultValue(.75F)]
        public float BubbleGap { get; set; } = .75F;

        #endregion

        #region 方法

        public bool AddToBottom(IChatItem it, bool force = false)
        {
            if (force)
            {
                Items.Add(it);
                ToBottom();
                return true;
            }
            else
            {
                bool isbutt = IsBottom;
                Items.Add(it);
                if (isbutt) ToBottom();
                return isbutt;
            }
        }
        /// <summary>
        /// 在控件顶部插入消息项
        /// </summary>
        public void AddToTop(IChatItem it)
        {
            if (items == null) return;

            // 记录原滚动条位置
            int oldScrollY = ScrollBar.ValueY;

            // 插入到顶部
            items.Insert(0, it);

            // 重新布局
            // LayoutItems(); // 你可能需要调用控件内部的布局方法更新 rect

            // 恢复滚动条位置
            ScrollBar.ValueY = oldScrollY + it.rect.Height;
        }
        public bool IsBottom
        {
            get
            {
                if (ScrollBar.Show) return ScrollBar.Value == ScrollBar.VrValueI;
                else return true;
            }
        }

        public void ToBottom() => ScrollBar.Value = ScrollBar.VrValueI;

        /// <summary>
        /// 滚动到指定行
        /// </summary>
        /// <param name="i">行</param>
        /// <param name="force">是否强制滚动</param>
        /// <returns>返回滚动量</returns>
        public int ScrollLine(int i, bool force = false)
        {
            if (items == null || !ScrollBar.ShowY) return 0;
            return ScrollLine(i, items, force);
        }

        int ScrollLine(int i, ChatItemCollection items, bool force = false)
        {
            if (!ScrollBar.ShowY) return 0;
            var selectRow = items[i];
            int sy = ScrollBar.ValueY;
            if (force)
            {
                ScrollBar.ValueY = items[i].rect.Y;
                return sy - ScrollBar.ValueY;
            }
            else
            {
                if (selectRow.rect.Y < sy || selectRow.rect.Bottom > sy + Height)
                {
                    ScrollBar.ValueY = items[i].rect.Y;
                    return sy - ScrollBar.ValueY;
                }
            }
            return 0;
        }

        #endregion

        #region 渲染

        protected override void OnDraw(DrawEventArgs e)
        {
            if (items == null || items.Count == 0)
            {
                base.OnDraw(e);
                return;
            }
            var g = e.Canvas;
            float sy = ScrollBar.Value, radius = Config.Dpi * 8F;
            g.TranslateTransform(0, -sy);
            using (var selection = new SolidBrush(SelectionColor))
            using (var selectionme = new SolidBrush(SelectionColorMe))
            using (var foreBubble = new SolidBrush(ForeBubble ?? Color.Black))
            using (var bgBubble = new SolidBrush(BackBubble ?? Color.White))
            using (var bgActiveBubble = new SolidBrush(BackActiveBubble ?? Colour.FillQuaternary.Get("ChatList", ColorScheme)))
            using (var foreBubbleme = new SolidBrush(ForeBubbleMe ?? Color.White))
            using (var bgBubbleme = new SolidBrush(BackBubbleMe ?? Color.FromArgb(0, 153, 255)))
            using (var bgActiveBubbleme = new SolidBrush(BackActiveBubbleMe ?? Color.FromArgb(0, 134, 224)))
            {
                foreach (var it in items) PaintItem(g, it, e.Rect, sy, radius, selection, selectionme, foreBubble, bgBubble, bgActiveBubble, foreBubbleme, bgBubbleme, bgActiveBubbleme);
            }
            g.ResetTransform();
            ScrollBar.Paint(g);
            base.OnDraw(e);
        }

        StringFormat SFL = Helper.SF(tb: StringAlignment.Near);

        void PaintItem(Canvas g, IChatItem it, Rectangle rect, float sy, float radius, SolidBrush selection, SolidBrush selectionme, SolidBrush forebubble, SolidBrush bgbubble, SolidBrush bgActiveBubble, SolidBrush forebubbleme, SolidBrush bgbubbleme, SolidBrush bgActiveBubbleme)
        {
            it.show = it.Show && it.rect.Y > sy - rect.Height - it.rect.Height && it.rect.Bottom < ScrollBar.Value + ScrollBar.ReadSize + it.rect.Height;
            if (it.show)
            {
                if (it is TextChatItem text)
                {
                    using (var path = text.rect_read.RoundPath(radius))
                    {
                        using (var brush = new SolidBrush(Colour.TextTertiary.Get("ChatList", ColorScheme)))
                        {
                            g.String(text.Name, Font, brush, text.rect_name, SFL);
                        }
                        if (text.Me)
                        {
                            g.Fill(bgbubbleme, path);
                            if (text.selectionLength > 0) g.Fill(bgActiveBubbleme, path);
                            PaintItemText(g, text, forebubbleme, selectionme);
                        }
                        else
                        {
                            g.Fill(bgbubble, path);
                            if (text.selectionLength > 0) g.Fill(bgActiveBubble, path);
                            PaintItemText(g, text, forebubble, selection);
                        }
                    }
                    if (IconLess) return;
                    if (text.Icon != null) g.Image(text.rect_icon, text.Icon, TFit.Cover, 0, true);
                }
                else if (it is ImageChatItem imageItem)
                    PaintItemImage(g, imageItem, radius, forebubble, bgbubble, forebubbleme, bgbubbleme);
                else if (it is VideoChatItem videoItem)
                    PaintItemVideo(g, videoItem, radius, forebubble, bgbubble, forebubbleme, bgbubbleme);
                else if (it is FileChatItem file)
                    PaintItemFile(g, file, radius, forebubble, bgbubble, forebubbleme, bgbubbleme);
                else if (it is VoiceChatItem voice)
                    PaintItemVoice(g, voice, radius, forebubble, bgbubble, forebubbleme, bgbubbleme);
                else if (it is LocationChatItem location)
                    PaintItemLocation(g, location, radius, forebubble, bgbubble, forebubbleme, bgbubbleme);
            }
        }

        void PaintItemText(Canvas g, TextChatItem text, SolidBrush fore, SolidBrush selection)
        {
            if (text.selectionLength > 0)
            {
                int end = text.selectionStartTemp + text.selectionLength - 1;
                if (end > text.cache_font.Length - 1) end = text.cache_font.Length - 1;
                CacheFont first = text.cache_font[text.selectionStartTemp];
                for (int i = text.selectionStartTemp; i <= end; i++)
                {
                    var last = text.cache_font[i];
                    if (i == end) g.Fill(selection, new Rectangle(first.rect.X, first.rect.Y, last.rect.Right - first.rect.X, first.rect.Height));
                    else if (first.rect.Y != last.rect.Y || last.retun)
                    {
                        last = text.cache_font[i - 1];
                        g.Fill(selection, new Rectangle(first.rect.X, first.rect.Y, last.rect.Right - first.rect.X, first.rect.Height));
                        first = text.cache_font[i];
                    }
                }
            }
            if (text.HasEmoji)
            {
                using (var font = new Font(EmojiFont, Font.Size))
                {
                    foreach (var it in text.cache_font)
                    {
                        switch (it.type)
                        {
                            case GraphemeSplitter.STRE_TYPE.STR:
                                if (it.emoji)
                                {
                                    if (SvgDb.Emoji.TryGetValue(it.text, out var svg)) SvgExtend.GetImgExtend(g, svg, it.rect, fore.Color);
                                    else g.DrawText(it.text, font, fore, new Rectangle(it.rect.X - 20, it.rect.Y - 20, it.rect.Width + 40, it.rect.Height + 40));
                                }
                                else g.DrawText(it.text, Font, fore, it.rect);
                                break;
                            case GraphemeSplitter.STRE_TYPE.SVG:
                                using (var bmp_svg = SvgExtend.SvgToBmp(it.text))
                                {
                                    if (bmp_svg != null) g.Image(it.rect, bmp_svg, TFit.Cover, 0, false);
                                }
                                break;
                            case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                                using (var ms = new MemoryStream(Convert.FromBase64String(it.text.Substring(it.text.IndexOf(";base64,") + 8))))
                                using (var bmp_base64 = Image.FromStream(ms))
                                {
                                    g.Image(it.rect, bmp_base64, TFit.Contain, 0, false);
                                }
                                break;
                        }
                    }
                }
            }
            else
            {
                foreach (var it in text.cache_font)
                {
                    switch (it.type)
                    {
                        case GraphemeSplitter.STRE_TYPE.STR:
                            g.DrawText(it.text, Font, fore, it.rect);
                            break;
                        case GraphemeSplitter.STRE_TYPE.SVG:
                            using (var bmp_svg = SvgExtend.SvgToBmp(it.text))
                            {
                                if (bmp_svg != null) g.Image(it.rect, bmp_svg, TFit.Cover, 0, false);
                            }
                            break;
                        case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                            using (var ms = new MemoryStream(Convert.FromBase64String(it.text.Substring(it.text.IndexOf(";base64,") + 8))))
                            using (var bmp_base64 = Image.FromStream(ms))
                            {
                                g.Image(it.rect, bmp_base64, TFit.Contain, 0, false);
                            }
                            break;
                    }
                }
            }

            if (text.showlinedot)
            {
                int size = (int)(2 * Config.Dpi), w = size * 3;
                if (text.cache_font.Length > 0)
                {
                    var rect = text.cache_font[text.cache_font.Length - 1].rect;
                    using (var brush = new SolidBrush(Color.FromArgb(0, 153, 255)))
                    {
                        g.Fill(brush, new Rectangle(rect.Right - w / 2, rect.Bottom - size, w, size));
                    }
                }
                else
                {
                    using (var brush = new SolidBrush(Color.FromArgb(0, 153, 255)))
                    {
                        g.Fill(brush, new Rectangle(text.rect_read.X + (text.rect_read.Width - w) / 2, text.rect_read.Bottom - size, w, size));
                    }
                }
            }
        }

        void PaintItemImage(Canvas g, ImageChatItem item, float radius, SolidBrush forebubble, SolidBrush bgbubble, SolidBrush forebubbleme, SolidBrush bgbubbleme)
        {
            // 1. 绘制气泡背景（圆角可设置 radius）
            using (var path = item.rect_read.RoundPath(radius))
            {
                // 裁剪到气泡形状
                g.SetClip(path);

                // 绘制背景图片铺满气泡
                if (item.Image != null)
                {
                    g.Image(item.rect_read, item.Image, TFit.Cover, 0, false);
                    // TFit.Cover 保持比例铺满
                }

                g.ResetClip(); // 重置裁剪

                // 3. 绘制头像
                if (item.Icon != null)
                {
                    g.Image(item.rect_icon, item.Icon, TFit.Cover, 0, true);
                }

                // 4. 绘制昵称
                if (!string.IsNullOrEmpty(item.Name))
                {
                    using (var brush = new SolidBrush(Colour.TextTertiary.Get("ChatList", ColorScheme)))
                    {
                        g.String(item.Name, Font, brush, item.rect_name, Helper.SF(StringAlignment.Near));
                    }
                }
            }
        }

        void PaintItemVideo(Canvas g, VideoChatItem item, float radius, SolidBrush forebubble, SolidBrush bgbubble, SolidBrush forebubbleme, SolidBrush bgbubbleme)
        {
            using (var path = item.rect_read.RoundPath(radius))
            {
                // 1. 裁剪到圆角路径
                g.SetClip(path);

                // 2. 绘制缩略图填充整个气泡
                if (item.Thumbnail != null)
                {
                    g.Image(item.rect_read, item.Thumbnail, TFit.Cover, 0, false);
                }
                else
                {
                    g.Fill(new SolidBrush(Color.Gray), item.rect_read);
                }

                g.ResetClip(); // 重置裁剪

                // 3. 绘制透明播放按钮
                DrawPlayIcon(g, item.rect_read);

                // 4. 绘制头像
                if (item.Icon != null)
                {
                    g.Image(item.rect_icon, item.Icon, TFit.Cover, 0, true);
                }

                // 5. 绘制昵称
                if (!string.IsNullOrEmpty(item.Name))
                {
                    using (var brush = new SolidBrush(Colour.TextTertiary.Get("ChatList", ColorScheme)))
                    {
                        g.String(item.Name, Font, brush, item.rect_name, Helper.SF(StringAlignment.Near));
                    }
                }
            }
        }

        void PaintItemFile(Canvas g, FileChatItem file, float radius, SolidBrush fore, SolidBrush selection, SolidBrush bgbubble, SolidBrush bgbubbleme)
        {
            int padding = 6;      // 气泡内边距
            int iconSize = 40;    // 文件图标大小
            int downloadSize = 80; // 下载按钮大小

            // 1. 绘制气泡背景
            using (var path = file.rect_read.RoundPath(radius))
            {
                g.Fill(file.Me ? bgbubbleme : new SolidBrush(Color.White), path);
                if (file.selectionLength > 0)
                    g.Fill(selection, path);
            }

            // 2. 下载按钮 → 气泡正中
            int centerX = file.rect_read.X + file.rect_read.Width / 2;
            int centerY = file.rect_read.Y + file.rect_read.Height / 2;
            Rectangle rectDownload = new Rectangle(
                centerX - downloadSize / 2,
                centerY - downloadSize / 2,
                downloadSize,
                downloadSize
            );
            DrawDownloadIcon(g, rectDownload);

            // 3. 文件图标 → 右侧垂直居中
            int iconX = file.rect_read.Right - padding - iconSize;
            int iconY = file.rect_read.Y + (file.rect_read.Height - iconSize) / 2;
            Rectangle rectIcon = new Rectangle(iconX, iconY, iconSize, iconSize);
            using (var bmpSvg = SvgExtend.SvgToBmp("FileOutlined"))
            {
                if (bmpSvg != null)
                    g.Image(rectIcon, bmpSvg, TFit.Contain, 0, false);
            }

            // 4. 文件名 → 左侧，自动换行
            RectangleF rectFileName = new RectangleF(
                file.rect_read.X + padding,
                file.rect_read.Y + padding,
                file.rect_read.Width - iconSize - 3 * padding, // 留出右侧图标和空隙
                file.rect_read.Height - 2 * padding            // 顶部底部留空
            );
            using (var brushText = new SolidBrush(Color.Black))
            {
                g.String(file.FileName, Font, brushText, rectFileName, Helper.SF(StringAlignment.Near, StringAlignment.Near));
            }

            // 5. 头像
            if (file.Icon != null)
            {
                g.Image(file.rect_icon, file.Icon, TFit.Cover, 0, true);
            }

            // 6. 昵称
            if (!string.IsNullOrEmpty(file.Name))
            {
                using (var brush = new SolidBrush(Colour.TextTertiary.Get("ChatList", ColorScheme)))
                {
                    g.String(file.Name, Font, brush, file.rect_name, Helper.SF(StringAlignment.Near));
                }
            }
        }

        void PaintItemVoice(Canvas g, VoiceChatItem voice, float radius, SolidBrush forebubble, SolidBrush bgbubble, SolidBrush forebubbleme, SolidBrush bgbubbleme)
        {
            using (var path = voice.rect_read.RoundPath(radius)) // 用 rect_text 或 rect 作为气泡区域
            {
                // 鼠标悬停高亮
                var bubbleBrush = voice.Me ? bgbubbleme : bgbubble;

                // 填充气泡
                g.Fill(bubbleBrush, path);

                // 绘制图标 + 秒数
                DrawVoiceContent(g, voice, voice.Me ? forebubbleme : forebubble, voice.Color);
            }

            // 3. 绘制头像
            if (voice.Icon != null)
            {
                g.Image(voice.rect_icon, voice.Icon, TFit.Cover, 0, true);
            }

            // 4. 绘制昵称
            if (!string.IsNullOrEmpty(voice.Name))
            {
                using (var brush = new SolidBrush(Colour.TextTertiary.Get("ChatList", ColorScheme)))
                {
                    g.String(voice.Name, Font, brush, voice.rect_name, Helper.SF(StringAlignment.Near));
                }
            }
        }

        void PaintItemLocation(Canvas g, LocationChatItem location, float radius,SolidBrush forebubble, SolidBrush bgbubble, SolidBrush forebubbleme, SolidBrush bgbubbleme)
        {
            int padding = 6;   // 气泡内边距


            // 1. 绘制气泡背景
            using (var path = location.rect_read.RoundPath(radius))
            {
                var bubbleBrush = location.Me ? bgbubbleme : bgbubble;
                g.Fill(bubbleBrush, path);
            }

            // 文字绘制
            string text = location.LocationText ?? "查看位置";
            var textSize = g.MeasureString(text, Font);
            int textHeight = (int)textSize.Height;

            RectangleF rectText = new RectangleF(
                location.rect_read.X + padding,
                location.rect_read.Y + padding,
                location.rect_read.Width - 2 * padding,
                textHeight
            );

            var textBrush = location.Me ? forebubbleme : forebubble;
            g.String(text, Font, textBrush, rectText, Helper.SF(StringAlignment.Near, StringAlignment.Near));

            // 绘制图片 → 右下角
            if (location.ExternalImage != null)
            {
                int maxImgWidth = location.rect_read.Width - 2 * padding;
                int maxImgHeight = location.rect_read.Height - textHeight - 2 * padding; // 剩余空间

                if (maxImgHeight > 0)
                {
                    int imgWidth = location.ExternalImage.Width;
                    int imgHeight = location.ExternalImage.Height;

                    // 等比缩放，不超过剩余空间
                    float scale = Math.Min((float)maxImgWidth / imgWidth, (float)maxImgHeight / imgHeight);
                    imgWidth = (int)(imgWidth * scale);
                    imgHeight = (int)(imgHeight * scale);

                    // 右下角位置
                    int imgX = location.rect_read.X + location.rect_read.Width - padding - imgWidth;
                    int imgY = location.rect_read.Y + location.rect_read.Height - padding - imgHeight;

                    Rectangle imgRect = new Rectangle(imgX, imgY, imgWidth, imgHeight);
                    g.Image(imgRect, location.ExternalImage, TFit.Cover, 0, true);
                }
            }


            // 3. 绘制头像
            if (location.Icon != null)
            {
                g.Image(location.rect_icon, location.Icon, TFit.Cover, 0, true);
            }

            // 4. 绘制昵称
            if (!string.IsNullOrEmpty(location.Name))
            {
                using (var brush = new SolidBrush(Colour.TextTertiary.Get("ChatList", ColorScheme)))
                {
                    g.String(location.Name, Font, brush, location.rect_name, Helper.SF(StringAlignment.Near));
                }
            }
        }


        public ChatList() { ScrollBar = new ScrollBar(this); }

        protected override void Dispose(bool disposing)
        {
            ScrollBar.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #region 鼠标

        TextChatItem? mouseDown;
        Point oldMouseDown;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (items == null || items.Count == 0) return;

            int scrolly = ScrollBar.Value;

            if (ScrollBar.MouseDown(e.X, e.Y))
            {
                Focus();

                foreach (IChatItem it in Items)
                {
                    if (!it.show) continue;

                    // 文本处理
                    if (it is TextChatItem text)
                    {
                        text.SelectionLength = 0;

                        // 只有点击文本区域才选中
                        if (e.Button == MouseButtons.Left && text.ContainsRead(e.X, e.Y, 0, scrolly))
                        {
                            oldMouseDown = e.Location;
                            text.SelectionStart = GetCaretPostion(text, e.X, e.Y + scrolly);
                            mouseDown = text;
                        }

                        // 文本点击事件（可以在文本行内任意位置触发）
                        if (it.Contains(e.Location, 0, scrolly))
                            ItemClick?.Invoke(this, new ChatItemEventArgs(it, e));
                    }
                    // 图片处理
                    else if (it is ImageChatItem img)
                    {
                        // 仅点击图片显示区域触发事件
                        if (img.rect_read.Contains(new Point(e.X, e.Y + scrolly)))
                            ItemClick?.Invoke(this, new ChatItemEventArgs(it, e));
                    }
                    // 视频处理
                    else if (it is VideoChatItem video)
                    {
                        // 仅点击视频缩略图区域触发事件
                        if (video.rect_read.Contains(new Point(e.X, e.Y + scrolly)))
                            ItemClick?.Invoke(this, new ChatItemEventArgs(it, e));
                    }
                    else if (it is FileChatItem file)
                    {
                        // 仅点击视频缩略图区域触发事件
                        if (file.rect_read.Contains(new Point(e.X, e.Y + scrolly)))
                            ItemClick?.Invoke(this, new ChatItemEventArgs(it, e));
                    }
                    else if (it is VoiceChatItem voice)
                    {
                        // 只在气泡内触发
                        if (voice.rect_read.Contains(new Point(e.X, e.Y + scrolly)))
                        {
                            ItemClick?.Invoke(this, new ChatItemEventArgs(it, e));
                        }
                    }
                    else if (it is LocationChatItem location)
                    {
                        // 只在气泡内触发
                        if (location.rect_read.Contains(new Point(e.X, e.Y + scrolly)))
                        {
                            ItemClick?.Invoke(this, new ChatItemEventArgs(it, e));
                        }
                    }
                }
            }
        }

        bool mouseDownMove = false;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int scrolly = ScrollBar.Value;
            if (mouseDown != null)
            {
                mouseDownMove = true;
                SetCursor(CursorType.IBeam);
                var index = GetCaretPostion(mouseDown, oldMouseDown.X + (e.X - oldMouseDown.X), oldMouseDown.Y + scrolly + (e.Y - oldMouseDown.Y));
                mouseDown.SelectionLength = Math.Abs(index - mouseDown.selectionStart);
                if (index > mouseDown.selectionStart) mouseDown.selectionStartTemp = mouseDown.selectionStart;
                else mouseDown.selectionStartTemp = index;
                Invalidate();
            }
            else if (ScrollBar.MouseMove(e.X, e.Y))
            {
                if (items == null || items.Count == 0) return;
                int count = 0, hand = 0, ibeam = 0;
                foreach (IChatItem it in Items)
                {
                    if (it.show && it.Contains(e.Location, 0, scrolly))
                    {
                        if (it is TextChatItem text)
                        {
                            if (text.ContainsRead(e.X, e.Y, 0, scrolly)) ibeam++;
                        }
                        //if (it.Contains(e.Location, 0, (int)scrollY.Value, out var change))
                        //{
                        //    hand++;
                        //}
                        //if (change) count++;
                    }
                }
                if (ibeam > 0) SetCursor(CursorType.IBeam);
                else SetCursor(hand > 0);
                if (count > 0) Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (mouseDown != null && mouseDownMove)
            {
                int scrolly = ScrollBar.Value;
                var index = GetCaretPostion(mouseDown, e.X, e.Y + scrolly);
                if (mouseDown.selectionStart == index) mouseDown.SelectionLength = 0;
                else if (index > mouseDown.selectionStart)
                {
                    mouseDown.SelectionLength = Math.Abs(index - mouseDown.selectionStart);
                    mouseDown.SelectionStart = mouseDown.selectionStart;
                }
                else
                {
                    mouseDown.SelectionLength = Math.Abs(index - mouseDown.selectionStart);
                    mouseDown.SelectionStart = index;
                }
                Invalidate();
            }
            mouseDown = null;
            ScrollBar.MouseUp();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            ScrollBar.Leave();
            SetCursor(false);
            base.OnMouseLeave(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            ILeave();
            base.OnLostFocus(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            ILeave();
            base.OnLeave(e);
        }


        void ILeave()
        {
            ScrollBar.Leave();
            SetCursor(false);
            if (items == null || items.Count == 0) return;
            int count = 0;
            foreach (IChatItem it in Items)
            {
                if (it is TextChatItem text) text.SelectionLength = 0;
            }
            if (count > 0) Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            ScrollBar.MouseWheel(e);
            base.OnMouseWheel(e);
        }

        #endregion

        #region 事件

        /// <summary>
        /// 单击时发生
        /// </summary>
        [Description("单击时发生"), Category("行为")]
        public event ClickEventHandler? ItemClick;

        #endregion

        #region 键盘

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.A:
                    SelectAll();
                    break;
                case Keys.Control | Keys.C:
                    Copy();
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        void SelectAll()
        {
            foreach (IChatItem it in Items)
            {
                if (it is TextChatItem text && text.SelectionLength > 0)
                {
                    text.SelectionStart = 0;
                    text.selectionLength = text.cache_font.Length;
                    return;
                }
            }
        }

        void Copy()
        {
            foreach (IChatItem it in Items)
            {
                if (it is TextChatItem text && text.SelectionLength > 0)
                {
                    var _text = GetSelectionText(text);
                    if (_text == null) return;
                    this.ClipboardSetText(_text);
                    return;
                }
            }
        }
        string? GetSelectionText(TextChatItem text)
        {
            if (text.cache_font == null) return null;
            else
            {
                if (text.selectionLength > 0)
                {
                    int start = text.selectionStart, end = text.selectionLength;
                    int end_temp = start + end;
                    var texts = new List<string>(end);
                    foreach (var it in text.cache_font)
                    {
                        if (it.i >= start && end_temp > it.i) texts.Add(it.text);
                    }
                    return string.Join("", texts);
                }
                return null;
            }
        }

        #endregion

        #region 文本

        /// <summary>
        /// 通过坐标系查找光标位置
        /// </summary>
        int GetCaretPostion(TextChatItem item, int x, int y)
        {
            foreach (var it in item.cache_font)
            {
                if (it.rect.X <= x && it.rect.Right >= x && it.rect.Y <= y && it.rect.Bottom >= y)
                {
                    if (x > it.rect.X + it.rect.Width / 2) return it.i + 1;
                    else return it.i;
                }
            }
            var nearest = FindNearestFont(x, y, item.cache_font);
            if (nearest == null)
            {
                if (x > item.cache_font[item.cache_font.Length - 1].rect.Right) return item.cache_font.Length;
                else return 0;
            }
            else
            {
                if (x > nearest.rect.X + nearest.rect.Width / 2) return nearest.i + 1;
                else return nearest.i;
            }
        }

        /// <summary>
        /// 寻找最近的矩形和距离的辅助方法
        /// </summary>
        CacheFont? FindNearestFont(int x, int y, CacheFont[] cache_font)
        {
            CacheFont first = cache_font[0], last = cache_font[cache_font.Length - 1];
            if (x < first.rect.X && y < first.rect.Y) return first;
            else if (x > last.rect.X && y > last.rect.Y) return last;
            double minDistance = int.MaxValue;
            CacheFont? result = null;
            for (int i = 0; i < cache_font.Length; i++)
            {
                var it = cache_font[i];
                // 计算点到矩形四个边的最近距离，取最小值作为当前矩形的最近距离
                int distanceToLeft = Math.Abs(x - (it.rect.Left + it.rect.Width / 2)),
                    distanceToTop = Math.Abs(y - (it.rect.Top + it.rect.Height / 2));
                double currentMinDistance = new int[] { distanceToLeft, distanceToTop }.Average();

                // 如果当前矩形的最近距离比之前找到的最近距离小，更新最近距离和最近矩形信息
                if (currentMinDistance < minDistance)
                {
                    minDistance = currentMinDistance;
                    result = it;
                }
            }
            return result;
        }

        #endregion

        #region 布局

        protected override void OnFontChanged(EventArgs e)
        {
            ChangeList();
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            ChangeList();
            base.OnSizeChanged(e);
        }

        internal void ChangeList()
        {
            var rect = ClientRectangle;
            if (items == null || items.Count == 0 || (rect.Width == 0 || rect.Height == 0)) return;
            int y = 0;
            Helper.GDI(g =>
            {
                var size = g.MeasureString(Config.NullText, Font).Height;
                int item_height = (int)Math.Ceiling(size * 1.714),
                    gap = (int)Math.Round(item_height * BubbleGap),
                    itemGap = (int)(ItemGap * Config.Dpi),
                    spilt = item_height - gap, spilt2 = spilt * 2, max_width = (int)(rect.Width * .8F) - item_height;
                y = spilt;
                foreach (var it in items)
                {
                    it.PARENT = this;
                    if (it is TextChatItem text)
                        //FixFontWidth(g, Font, text, max_width, spilt2)
                        y += text.SetRect(rect, y, g, Font, FixFontWidth(g, Font, text, max_width, spilt2), size, spilt, spilt2, item_height, IconLess) + gap + itemGap;
                    else if (it is ImageChatItem img)
                        y += img.SetRect(rect, y, g, Font, FixImageSize(img, max_width), size, spilt, spilt2, item_height, IconLess) + gap + itemGap;
                    else if (it is VideoChatItem video)
                    {
                        y += video.SetRect(rect, y, g, Font, new Size(250, 140), size, spilt, spilt2, item_height, IconLess) + gap + itemGap;
                    }
                    else if (it is FileChatItem file)
                    {
                        y += file.SetRect(rect, y, g, Font, new Size(200, 80), size, spilt, spilt2, item_height, IconLess) + gap + itemGap;
                    }
                    else if (it is VoiceChatItem voice)
                    {//FixVoiceSize(g, Font, voice, 60, 300, 60, 40, spilt2)
                        y += voice.SetRect(rect, y, g, Font, FixVoiceSize(g, Font, voice, 60, 300, 60, 20, spilt2), size, spilt, spilt2, item_height, IconLess) + gap + itemGap;
                    }
                    else if (it is LocationChatItem location)
                    {
                        y += location.SetRect(rect, y, g, Font, new Size(200, 80), size, spilt, spilt2, item_height, IconLess) + gap + itemGap;
                    }
                }
            });
            ScrollBar.SetVrSize(y);
            ScrollBar.SizeChange(rect);
            return;
        }


        #region 字体

        internal Size FixFontWidth(Canvas g, Font Font, TextChatItem item, int max_width, int spilt)
        {
            item.HasEmoji = false;
            int font_height = 0;
            var font_widths = new List<CacheFont>(item.Text.Length);
            GraphemeSplitter.EachT(item.Text, 0, (str, type, nStart, nLen, nType) =>
            {
                string it = str.Substring(nStart, nLen);
                switch (type)
                {
                    case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                        using (var ms = new MemoryStream(Convert.FromBase64String(it.Substring(it.IndexOf(";base64,") + 8))))
                        using (var image = Image.FromStream(ms))
                        {
                            int imgWidth = image.Width;
                            int imgHeight = image.Height;
                            if (imgWidth > max_width)
                            {
                                float scaleRatio = (float)max_width / imgWidth;
                                imgWidth = max_width;
                                imgHeight = (int)(imgHeight * scaleRatio);
                            }
                            font_widths.Add(new CacheFont(it, false, imgWidth, type)
                            {
                                imageHeight = imgHeight
                            });
                        }
                        break;
                    case GraphemeSplitter.STRE_TYPE.SVG:
                        using (var svgImage = SvgExtend.SvgToBmp(it, font_height, font_height, null))
                        {
                            if (svgImage != null)
                            {
                                int svgWidth = svgImage.Width;
                                int svgHeight = svgImage.Height;
                                font_widths.Add(new CacheFont(it, false, svgWidth, type)
                                {
                                    imageHeight = svgHeight
                                });
                            }
                        }
                        break;
                    default:
                        if (nType == 18)
                        {
                            item.HasEmoji = true;
                            font_widths.Add(new CacheFont(it, true, 0, type));
                        }
                        else
                        {
                            if (it == "\t" || it == "\n" || it == "\r\n")
                            {
                                var sizefont = g.MeasureString(" ", Font);
                                if (font_height < sizefont.Height) font_height = sizefont.Height;
                                font_widths.Add(new CacheFont(it, false, (int)Math.Ceiling(sizefont.Width * 8F), type));
                            }
                            else
                            {
                                var sizefont = g.MeasureString(it, Font);
                                if (font_height < sizefont.Height) font_height = sizefont.Height;
                                font_widths.Add(new CacheFont(it, false, sizefont.Width, type));
                            }
                        }
                        break;
                }
                return true;
            });

            if (item.HasEmoji)
            {
                using (var font = new Font(EmojiFont, Font.Size))
                {
                    foreach (var it in font_widths)
                    {
                        if (it.emoji)
                        {
                            var sizefont = g.MeasureString(it.text, font);
                            if (font_height < sizefont.Height) font_height = sizefont.Height;
                            it.width = sizefont.Width;
                        }
                    }
                }
            }

            for (int j = 0; j < font_widths.Count; j++) { font_widths[j].i = j; }
            item.cache_font = font_widths.ToArray();

            int usex = 0, usey = 0, maxx = 0, maxy = 0;
            foreach (var it in item.cache_font)
            {
                if (it.text == "\r")
                {
                    it.retun = true;
                    continue;
                }
                if (it.text == "\n" || it.text == "\r\n")
                {
                    it.retun = true;
                    usey += font_height;
                    usex = 0;
                    continue;
                }
                else if (usex + it.width > max_width)
                {
                    usey += font_height;
                    usex = 0;
                }
                if (it.imageHeight.HasValue) it.rect = new Rectangle(usex, usey, it.width, it.imageHeight.Value);
                else it.rect = new Rectangle(usex, usey, it.width, font_height);
                if (maxx < it.rect.Right) maxx = it.rect.Right;
                if (maxy < it.rect.Bottom) maxy = it.rect.Bottom;
                usex += it.width;
            }

            return new Size(maxx + spilt, maxy + spilt);
        }
        internal Size FixVoiceSize(Canvas g, Font font, VoiceChatItem item, int minWidth, int maxWidth, int maxDuration, int height, int spilt)
        {
            // 1. 语音气泡宽度 = 随时长线性增长
            int bubbleWidth = minWidth + (int)((maxWidth - minWidth) * Math.Min(item.Duration, maxDuration) / maxDuration);

            // 2. 确保宽度至少能容纳时长文字
            int textWidth = (int)g.MeasureString(item.Duration + "``", font).Width; // 给点内边距
            bubbleWidth = Math.Max(bubbleWidth, textWidth);

            // 3. 高度固定（通常等于头像大小）
            int bubbleHeight = height;

            // 4. 返回气泡总尺寸（加上spilt作为额外间距）
            return new Size(bubbleWidth, bubbleHeight + spilt);
        }

        #endregion

        #region 图片
        internal Size FixImageSize(ImageChatItem imgItem, int maxWidth)
        {
            if (imgItem.Image == null)
                return new Size(100, 100); // 默认大小

            int w = imgItem.Image.Width;
            int h = imgItem.Image.Height;

            // 限制最大宽度
            if (w > maxWidth)
            {
                float scale = (float)maxWidth / w;
                w = maxWidth;
                h = (int)(h * scale);
            }

            // 限制最小高度，避免太小
            if (h < 50) h = 50;

            return new Size(w, h);
        }
        /// <summary>
        /// 在指定矩形中心绘制半透明播放按钮
        /// </summary>
        internal void DrawPlayIcon(Canvas g, Rectangle rect)
        {
            // 圆形背景
            int size = Math.Min(rect.Width, rect.Height) / 3; // 控制图标大小
            int centerX = rect.X + rect.Width / 2;
            int centerY = rect.Y + rect.Height / 2;
            var circleRect = new Rectangle(centerX - size / 2, centerY - size / 2, size, size);

            using (var brush = new SolidBrush(Color.FromArgb(128, Color.Black))) // 半透明黑色
            {
                g.FillEllipse(brush, circleRect);
            }

            // 绘制三角形
            Point[] triangle =
            {
                new Point(centerX - size / 4, centerY - size / 3),
                new Point(centerX - size / 4, centerY + size / 3),
                new Point(centerX + size / 3, centerY)
            };
            using (var brush = new SolidBrush(Color.White))
            {
                g.FillPolygon(brush, triangle);
            }
        }
        #endregion

        #region 文件
        /// <summary>
        /// 在指定矩形中心绘制半透明下载按钮
        /// </summary>
        internal void DrawDownloadIcon(Canvas g, Rectangle rect)
        {
            // 圆形背景
            int size = Math.Min(rect.Width, rect.Height) / 3; // 控制图标大小
            int centerX = rect.X + rect.Width / 2;
            int centerY = rect.Y + rect.Height / 2;
            var circleRect = new Rectangle(centerX - size / 2, centerY - size / 2, size, size);

            using (var brush = new SolidBrush(Color.FromArgb(128, Color.Black))) // 半透明黑色
            {
                g.FillEllipse(brush, circleRect);
            }

            // 绘制向下箭头
            Point[] arrow =
            {
                new Point(centerX - size / 4, centerY - size / 8), // 左上
                new Point(centerX + size / 4, centerY - size / 8), // 右上
                new Point(centerX, centerY + size / 4)             // 底部
    };
            using (var brush = new SolidBrush(Color.White))
            {
                g.FillPolygon(brush, arrow);
            }

            // 绘制箭头的竖线（可选）
            int lineWidth = Math.Max(1, size / 8);
            using (var pen = new Pen(Color.White, lineWidth))
            {
                g.DrawLine(pen, centerX, centerY - size / 4, centerX, centerY - size / 8);
            }
        }

        #endregion

        #region 语音
        /// <summary>
        /// 绘制语音内容：喇叭图标 + 时长文本
        /// </summary>
        /// <summary>
        /// 绘制语音内容：矢量喇叭图标 + 秒数文本（靠左垂直居中）
        /// </summary>
        void DrawVoiceContent(Canvas g, VoiceChatItem voice, SolidBrush brush, Color? color = null)
        {
            // 固定图标大小（不要用 rect_icon.Width，这样图标太大）
            int iconSize = 16;
            int iconX = voice.rect_text.X + 5; // 左边内边距
            int iconY = voice.rect_text.Y + (voice.rect_text.Height - iconSize) / 2;
            Rectangle rectIcon = new Rectangle(iconX, iconY, iconSize, iconSize);

            // 使用 AntdUI 自带矢量图
            using (var bmpSvg = SvgExtend.SvgToBmp("SoundOutlined", 32, 32, color ?? Color.Black))
            {
                if (bmpSvg != null)
                    g.Image(rectIcon, bmpSvg, TFit.Cover, 0, true);
            }

            // 绘制秒数文本 → 紧贴图标，垂直居中
            // 绘制文本，播放中颜色不同
            string text = voice.Duration + "\"";
            var textSize = g.MeasureString(text, SystemFonts.DefaultFont);
            int textX = rectIcon.Right + 5;
            int textY = voice.rect_text.Y + (voice.rect_text.Height - (int)textSize.Height) / 2;

            g.String(text, SystemFonts.DefaultFont, new SolidBrush(color ?? Color.Black),
                new Rectangle(textX, textY, (int)textSize.Width, (int)textSize.Height), SFL);
        }
        #endregion

        #endregion

    }
    public class ChatItemCollection : iCollection<IChatItem>
    {
        public ChatItemCollection(ChatList it)
        {
            BindData(it);
        }

        internal ChatItemCollection BindData(ChatList it)
        {
            action = render =>
            {
                if (render) it.ChangeList();
                it.Invalidate();
            };
            return this;
        }
    }

    public class TextChatItem : IChatItem
    {
        public TextChatItem(string text)
        {
            _text = text;
        }
        public TextChatItem(string text, Image? icon)
        {
            _text = text;
            _icon = icon;
        }
        public TextChatItem(string text, Image? icon, string name)
        {
            _text = text;
            _name = name;
            _icon = icon;
        }

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category("数据"), DefaultValue(null)]
        public string? ID { get; set; }

        /// <summary>
        /// 本人
        /// </summary>
        [Description("本人"), Category("行为"), DefaultValue(false)]
        public bool Me { get; set; }

        Image? _icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标"), Category("外观"), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidates();
            }
        }

        string? _name;
        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称"), Category("外观"), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        string _text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category("外观")]
        public string Text
        {
            get => _text;
            set
            {
                if (_text == value) return;
                _text = value;
                Invalidates();
            }
        }

        ITask? task;
        internal bool showlinedot = false;
        bool loading;
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                task?.Dispose();
                task = null;
                showlinedot = false;
                if (value && PARENT != null)
                {
                    task = new ITask(PARENT, () =>
                    {
                        showlinedot = !showlinedot;
                        Invalidate();
                        return loading;
                    }, 200);
                }
                else Invalidate();
            }
        }

        #region 布局

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }
            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);

            foreach (var it in cache_font)
            {
                it.SetOffset(rect_text.Location);
            }

            Show = true;
            return rect.Height;
        }

        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }

        internal bool ContainsRead(int x, int y, int sx, int sy) => rect_text.Contains(new Point(x + sx, y + sy));

        #endregion

        #region 字体相关

        internal bool HasEmoji = false;
        internal CacheFont[] cache_font = new CacheFont[0];

        internal int selectionStart = 0, selectionStartTemp = 0, selectionLength = 0;
        /// <summary>
        /// 所选文本的起点
        /// </summary>
        [Browsable(false), DefaultValue(0)]
        public int SelectionStart
        {
            get => selectionStart;
            set
            {
                if (value < 0) value = 0;
                else if (value > 0)
                {
                    if (cache_font == null) value = 0;
                    else if (value > cache_font.Length) value = cache_font.Length;
                }
                if (selectionStart == value) return;
                selectionStart = selectionStartTemp = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 所选文本的长度
        /// </summary>
        [Browsable(false), DefaultValue(0)]
        public int SelectionLength
        {
            get => selectionLength;
            set
            {
                if (selectionLength == value) return;
                selectionLength = value;
                Invalidate();
            }
        }

        #endregion

        #region 设置

        public TextChatItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public TextChatItem SetName(string? value)
        {
            _name = value;
            return this;
        }

        public TextChatItem SetIcon(Image? img)
        {
            _icon = img;
            return this;
        }

        public TextChatItem SetLoading(bool value = true)
        {
            loading = value;
            return this;
        }

        public TextChatItem SetMe(bool value = true)
        {
            Me = value;
            return this;
        }

        public TextChatItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }

    public class ImageChatItem : IChatItem
    {
        public ImageChatItem(Image? image)
        {
            _image = image;
        }
        public ImageChatItem(Image? image, Image? icon)
        {
            _image = image;
            _icon = icon;
        }
        public ImageChatItem(Image? image, Image? icon, string name)
        {
            _image = image;
            _name = name;
            _icon = icon;
        }
        public ImageChatItem(Image? image, string? url, Image? icon, string name)
        {
            _image = image;
            _name = name;
            _icon = icon;
            _url = url;
        }
        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category("数据"), DefaultValue(null)]
        public string? ID { get; set; }

        /// <summary>
        /// 本人
        /// </summary>
        [Description("本人"), Category("行为"), DefaultValue(false)]
        public bool Me { get; set; }

        Image? _icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标"), Category("外观"), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidates();
            }
        }

        string? _name;
        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称"), Category("外观"), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        Image? _image;
        /// <summary>
        /// 图片
        /// </summary>
        [Description("图片"), Category("外观")]
        public Image Image
        {
            get => _image;
            set
            {
                if (_image == value) return;
                _image = value;
                Invalidates();
            }
        }

        string? _url;
        /// <summary>
        /// 图片链接
        /// </summary>
        [Description("图片链接"), Category("外观")]
        public string Url
        {
            get => _url;
            set
            {
                if (_url == value) return;
                _url = value;
                Invalidates();
            }
        }
        ITask? task;
        internal bool showlinedot = false;
        bool loading;
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                task?.Dispose();
                task = null;
                showlinedot = false;
                if (value && PARENT != null)
                {
                    task = new ITask(PARENT, () =>
                    {
                        showlinedot = !showlinedot;
                        Invalidate();
                        return loading;
                    }, 200);
                }
                else Invalidate();
            }
        }

        #region 布局

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }
            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);
            foreach (var it in cache_font)
            {
                it.SetOffset(rect_text.Location);
            }

            Show = true;
            return rect.Height;
        }


        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }

        internal bool ContainsRead(int x, int y, int sx, int sy) => rect_text.Contains(new Point(x + sx, y + sy));

        #endregion

        #region 字体相关

        internal bool HasEmoji = false;
        internal CacheFont[] cache_font = new CacheFont[0];

        internal int selectionStart = 0, selectionStartTemp = 0, selectionLength = 0;
        /// <summary>
        /// 所选文本的起点
        /// </summary>
        [Browsable(false), DefaultValue(0)]
        public int SelectionStart
        {
            get => selectionStart;
            set
            {
                if (value < 0) value = 0;
                else if (value > 0)
                {
                    if (cache_font == null) value = 0;
                    else if (value > cache_font.Length) value = cache_font.Length;
                }
                if (selectionStart == value) return;
                selectionStart = selectionStartTemp = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 所选文本的长度
        /// </summary>
        [Browsable(false), DefaultValue(0)]
        public int SelectionLength
        {
            get => selectionLength;
            set
            {
                if (selectionLength == value) return;
                selectionLength = value;
                Invalidate();
            }
        }

        #endregion

        #region 设置

        public ImageChatItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public ImageChatItem SetName(string? value)
        {
            _name = value;
            return this;
        }

        public ImageChatItem SetIcon(Image? img)
        {
            _icon = img;
            return this;
        }

        public ImageChatItem SetLoading(bool value = true)
        {
            loading = value;
            return this;
        }

        public ImageChatItem SetMe(bool value = true)
        {
            Me = value;
            return this;
        }

        public ImageChatItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }

    public class VideoChatItem : IChatItem
    {
        public VideoChatItem(string url, Image? thumbnail, Image? icon, string name)
        {
            _url = url;
            _thumbnail = thumbnail;
            _name = name;
            _icon = icon;
        }

        [Description("ID"), Category("数据"), DefaultValue(null)]
        public string? ID { get; set; }

        [Description("本人"), Category("行为"), DefaultValue(false)]
        public bool Me { get; set; }

        Image? _thumbnail;
        [Description("缩略图"), Category("外观"), DefaultValue(null)]
        public Image? Thumbnail
        {
            get => _thumbnail;
            set
            {
                if (_thumbnail == value) return;
                _thumbnail = value;
                Invalidates();
            }
        }

        Image? _icon;
        [Description("图标"), Category("外观"), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidates();
            }
        }

        string? _name;
        [Description("名称"), Category("外观"), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        string _url;
        [Description("视频链接"), Category("外观")]
        public string Url
        {
            get => _url;
            set
            {
                if (_url == value) return;
                _url = value;
                Invalidates();
            }
        }

        ITask? task;
        internal bool showlinedot = false;
        bool loading;
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                task?.Dispose();
                task = null;
                showlinedot = false;
                if (value && PARENT != null)
                {
                    task = new ITask(PARENT, () =>
                    {
                        showlinedot = !showlinedot;
                        Invalidate();
                        return loading;
                    }, 200);
                }
                else Invalidate();
            }
        }

        #region 布局

        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, (int)size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, (int)size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }

            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);
            foreach (var it in cache_font) it.SetOffset(rect_text.Location);

            Show = true;
            return rect.Height;
        }

        // 判断点击是否在视频缩略图范围
        internal bool ContainsThumbnail(Point pt) => rect_read.Contains(pt);

        #endregion

        #region 绘制圆角缩略图

        private int cornerRadius = 16; // 圆角半径

        internal void DrawThumbnail(Graphics g)
        {
            if (Thumbnail == null || rect_read == Rectangle.Empty) return;

            using (GraphicsPath path = GetRoundRect(rect_read, cornerRadius))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.SetClip(path);
                g.DrawImage(Thumbnail, rect_read);
                g.ResetClip();

                // 可选：画边框
                using (Pen pen = new Pen(Color.Gray, 1))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        public static GraphicsPath GetRoundRect(Rectangle rect, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90); // 左上
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90); // 右上
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90); // 右下
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90); // 左下
            path.CloseFigure();
            return path;
        }

        #endregion

        #region 字体相关

        internal bool HasEmoji = false;
        internal CacheFont[] cache_font = new CacheFont[0];

        internal int selectionStart = 0, selectionStartTemp = 0, selectionLength = 0;

        [Browsable(false), DefaultValue(0)]
        public int SelectionStart
        {
            get => selectionStart;
            set
            {
                if (value < 0) value = 0;
                else if (value > 0)
                {
                    if (cache_font == null) value = 0;
                    else if (value > cache_font.Length) value = cache_font.Length;
                }
                if (selectionStart == value) return;
                selectionStart = selectionStartTemp = value;
                Invalidate();
            }
        }

        [Browsable(false), DefaultValue(0)]
        public int SelectionLength
        {
            get => selectionLength;
            set
            {
                if (selectionLength == value) return;
                selectionLength = value;
                Invalidate();
            }
        }

        #endregion

        #region 设置方法

        public VideoChatItem SetID(string? value) { ID = value; return this; }
        public VideoChatItem SetName(string? value) { _name = value; return this; }
        public VideoChatItem SetIcon(Image? img) { _icon = img; return this; }
        public VideoChatItem SetLoading(bool value = true) { loading = value; return this; }
        public VideoChatItem SetMe(bool value = true) { Me = value; return this; }
        public VideoChatItem SetTag(object? value) { Tag = value; return this; }

        #endregion
    }

    public class FileChatItem : IChatItem
    {
        public FileChatItem(string fileName, string url, Image? icon, string name)
        {
            _fileName = fileName;
            _url = url;
            _name = name;
            _icon = icon;
        }

        [Description("ID"), Category("数据"), DefaultValue(null)]
        public string? ID { get; set; }

        [Description("本人"), Category("行为"), DefaultValue(false)]
        public bool Me { get; set; }

        Image? _icon;
        [Description("图标"), Category("外观"), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidates();
            }
        }

        string? _name;
        [Description("名称"), Category("外观"), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        string _fileName;
        [Description("文件名"), Category("外观")]
        public string FileName
        {
            get => _fileName;
            set
            {
                if (_fileName == value) return;
                _fileName = value;
                Invalidates();
            }
        }
        string _url;
        [Description("文件链接"), Category("外观")]
        public string Url
        {
            get => _url;
            set
            {
                if (_url == value) return;
                _url = value;
                Invalidates();
            }
        }

        ITask? task;
        internal bool showlinedot = false;
        bool loading;
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                task?.Dispose();
                task = null;
                showlinedot = false;
                if (value && PARENT != null)
                {
                    task = new ITask(PARENT, () =>
                    {
                        showlinedot = !showlinedot;
                        Invalidate();
                        return loading;
                    }, 200);
                }
                else Invalidate();
            }
        }

        #region 布局

        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, (int)size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    rect_icon = iconLess ? Rectangle.Empty : new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, (int)size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }

            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);
            foreach (var it in cache_font) it.SetOffset(rect_text.Location);

            Show = true;
            return rect.Height;
        }

        // 判断点击是否在视频缩略图范围
        internal bool ContainsThumbnail(Point pt) => rect_read.Contains(pt);

        #endregion

        #region 字体相关

        internal bool HasEmoji = false;
        internal CacheFont[] cache_font = new CacheFont[0];

        internal int selectionStart = 0, selectionStartTemp = 0, selectionLength = 0;

        [Browsable(false), DefaultValue(0)]
        public int SelectionStart
        {
            get => selectionStart;
            set
            {
                if (value < 0) value = 0;
                else if (value > 0)
                {
                    if (cache_font == null) value = 0;
                    else if (value > cache_font.Length) value = cache_font.Length;
                }
                if (selectionStart == value) return;
                selectionStart = selectionStartTemp = value;
                Invalidate();
            }
        }

        [Browsable(false), DefaultValue(0)]
        public int SelectionLength
        {
            get => selectionLength;
            set
            {
                if (selectionLength == value) return;
                selectionLength = value;
                Invalidate();
            }
        }

        #endregion

        #region 设置方法

        public FileChatItem SetID(string? value) { ID = value; return this; }
        public FileChatItem SetName(string? value) { _name = value; return this; }
        public FileChatItem SetIcon(Image? img) { _icon = img; return this; }
        public FileChatItem SetLoading(bool value = true) { loading = value; return this; }
        public FileChatItem SetMe(bool value = true) { Me = value; return this; }
        public FileChatItem SetTag(object? value) { Tag = value; return this; }

        #endregion

        /// <summary>
        /// 绘制下载图标 (⬇)
        /// </summary>
        internal void DrawDownloadIcon(Canvas g, Rectangle rect)
        {
            // 箭头竖线部分
            int centerX = rect.X + rect.Width / 2;
            int topY = rect.Y + rect.Height / 4;
            int bottomY = rect.Y + rect.Height * 2 / 3;

            using (var pen = new Pen(Color.Blue, 2))
            {
                // 竖线
                g.DrawLine(pen, centerX, topY, centerX, bottomY);

                // 箭头
                Point[] arrow =
                {
            new Point(centerX - rect.Width / 6, bottomY - rect.Height / 8),
            new Point(centerX + rect.Width / 6, bottomY - rect.Height / 8),
            new Point(centerX, rect.Y + rect.Height - rect.Height / 6)
        };
                g.FillPolygon(Brushes.Blue, arrow);

                // 下方横线
                int lineY = rect.Y + rect.Height - 5;
                g.DrawLine(pen, rect.X + rect.Width / 4, lineY, rect.X + rect.Width * 3 / 4, lineY);
            }
        }

    }

    public class VoiceChatItem : IChatItem
    {
        public VoiceChatItem(string url, int duration, Image? icon = null, string? name = null)
        {
            _url = url;
            _duration = duration;
            _icon = icon;
            _name = name;
        }

        [Description("ID"), Category("数据"), DefaultValue(null)]
        public string? ID { get; set; }

        [Description("本人"), Category("行为"), DefaultValue(false)]
        public bool Me { get; set; }

        Image? _icon;
        [Description("图标"), Category("外观"), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidate();
            }
        }

        string? _name;
        [Description("名称"), Category("外观"), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        Color _color = Color.Black; // 颜色
        [Description("color"), Category("外观")]
        public Color Color
        {
            get => _color;
            set
            {
                if (_color == value) return;
                _color = value;
                Invalidate();
            }
        }
        string _url; // 路径
        [Description("url"), Category("外观")]
        public string Url
        {
            get => _url;
            set
            {
                if (_url == value) return;
                _url = value;
                Invalidate();
            }
        }

        int _duration; // 秒
        [Description("语音时长(秒)"), Category("外观")]
        public int Duration
        {
            get => _duration;
            set
            {
                if (_duration == value) return;
                _duration = value;
                Invalidate();
            }
        }

        #region 布局
        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }
        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }
            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);

            foreach (var it in cache_font)
            {
                it.SetOffset(rect_text.Location);
            }

            Show = true;
            return rect.Height;
        }

        #endregion
        #region 字体
        internal CacheFont[] cache_font = new CacheFont[0];
        #endregion
        #region 设置方法
        public VoiceChatItem SetID(string? value) { ID = value; return this; }
        public VoiceChatItem SetName(string? value) { _name = value; return this; }
        public VoiceChatItem SetIcon(Image? img) { _icon = img; return this; }
        public VoiceChatItem SetMe(bool value = true) { Me = value; return this; }
        #endregion
    }

    public class LocationChatItem : IChatItem
    {
        public LocationChatItem(string type, string locationText, Image image,double longitude, double latitude, Image? icon = null, string? name = null)
        {
            _externalImage = image;
            _type = type;
            _locationText = locationText;
            _longitude = longitude;
            _latitude = latitude;
            _icon = icon;
            _name = name;
        }

        [Description("ID"), Category("数据"), DefaultValue(null)]
        public string? ID { get; set; }

        [Description("本人"), Category("行为"), DefaultValue(false)]
        public bool Me { get; set; }

        Image? _icon;
        [Description("图标"), Category("外观"), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidate();
            }
        }

        string? _name;
        [Description("名称"), Category("外观"), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        Image? _externalImage;
        [Description("缩略图"), Category("外观")]
        public Image ExternalImage
        {
            get => _externalImage;
            set
            {
                if (_externalImage == value) return;
                _externalImage = value;
                Invalidate();
            }
        }

        string? _type; // 地图类型
        [Description("地图类型"), Category("外观")]
        public string Type
        {
            get => _type;
            set
            {
                if (_type == value) return;
                _type = value;
                Invalidate();
            }
        }

        string? _locationText; // 文本
        [Description("文本"), Category("外观")]
        public string LocationText
        {
            get => _locationText;
            set
            {
                if (_locationText == value) return;
                _locationText = value;
                Invalidate();
            }
        }

        double _longitude; // 经度
        [Description("经度"), Category("外观")]
        public double Longitude
        {
            get => _longitude;
            set
            {
                if (_longitude == value) return;
                _longitude = value;
                Invalidate();
            }
        }

        double _latitude; // 纬度
        [Description("纬度"), Category("外观")]
        public double Latitude
        {
            get => _latitude;
            set
            {
                if (_latitude == value) return;
                _latitude = value;
                Invalidate();
            }
        }

        #region 布局
        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }
            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);

            foreach (var it in cache_font)
            {
                it.SetOffset(rect_text.Location);
            }

            Show = true;
            return rect.Height;
        }


        #endregion
        #region 字体
        internal CacheFont[] cache_font = new CacheFont[0];
        #endregion
        #region 设置方法
        public LocationChatItem SetID(string? value) { ID = value; return this; }
        public LocationChatItem SetName(string? value) { _name = value; return this; }
        public LocationChatItem SetIcon(Image? img) { _icon = img; return this; }
        public LocationChatItem SetMe(bool value = true) { Me = value; return this; }
        #endregion
    }

    public class IChatItem
    {
        public IChatItem() { }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category("数据"), DefaultValue(null)]
        public object? Tag { get; set; }

        internal void Invalidate() => PARENT?.Invalidate();
        internal void Invalidates()
        {
            if (PARENT == null) return;
            PARENT.ChangeList();
            PARENT.Invalidate();
        }

        internal bool show { get; set; }
        internal bool Show { get; set; }

        internal ChatList? PARENT { get; set; }

        internal Rectangle rect { get; set; }

        internal bool Contains(Point point, int x, int y) => rect.Contains(new Point(point.X + x, point.Y + y));
    }

    internal class CacheFont
    {
        public CacheFont(string _text, bool _emoji, int _width, GraphemeSplitter.STRE_TYPE Type)
        {
            text = _text;
            emoji = _emoji;
            width = _width;
            type = Type;
        }
        public int i { get; set; }
        public string text { get; set; }
        Rectangle _rect;
        public Rectangle rect
        {
            get => _rect;
            set { _rect = value; }
        }
        internal void SetOffset(Point point)
        {
            _rect.Offset(point);
        }
        public bool emoji { get; set; }
        public bool retun { get; set; }
        public int width { get; set; }
        public GraphemeSplitter.STRE_TYPE type { get; set; }
        public int? imageHeight { get; set; }
    }

}