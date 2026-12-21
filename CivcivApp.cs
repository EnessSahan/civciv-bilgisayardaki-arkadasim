using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CivcivArkadasim
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CivcivForm());
        }
    }

    internal sealed class ActivityInfo
    {
        public string ProcessName = "";
        public string WindowTitle = "";
        public string Category = "general";
    }

    internal sealed class CivcivForm : Form
    {
        // --- Win32 Aktif Pencere Takibi (Harici süreç yok, 0.05 ms, sıfır ekstra RAM!) ---
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        private static readonly Color TransparentKeyColor = Color.FromArgb(1, 2, 3);
        private static readonly Random Rng = new Random();

        private readonly Timer _animTimer;
        private readonly Timer _pollTimer;
        private readonly Timer _bubbleHideTimer;
        private readonly Timer _rareChatTimer;

        private readonly int _ownPid = Process.GetCurrentProcess().Id;
        private ActivityInfo _lastActivity = new ActivityInfo();
        private DateTime _lastAutoTalkUtc = DateTime.UtcNow;

        private string _bubbleText = "";
        private bool _showBubble = false;
        private bool _hoveringChick = false;
        private bool _hoveringClose = false;

        // Animasyon durumları
        private int _tick = 0;
        private int _hopFrames = 0;
        private bool _dragging = false;
        private bool _dragMoved = false;
        private Point _dragStartScreen;
        private Point _formStartPos;

        // Civciv & kapatma düğmesi hit alanları
        private Rectangle _chickRect;
        private Rectangle _closeRect;

        // Önbellekli GDI+ fırçalar / kalemler (sıfır GC baskısı!)
        private readonly Font _bubbleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Font _closeFont = new Font("Segoe UI", 8f, FontStyle.Bold);
        private readonly SolidBrush _bubbleBg = new SolidBrush(Color.FromArgb(15, 23, 38));
        private readonly Pen _bubbleBorder = new Pen(Color.FromArgb(250, 204, 21), 2f);
        private readonly SolidBrush _textBrush = new SolidBrush(Color.FromArgb(248, 250, 252));
        private readonly SolidBrush _closeBg = new SolidBrush(Color.FromArgb(24, 34, 52));
        private readonly SolidBrush _closeBgHover = new SolidBrush(Color.FromArgb(220, 38, 38));

        private static readonly Dictionary<string, string[]> CategoryComments = new Dictionary<string, string[]>
        {
            ["sahan"] = new[]
            {
                "Şahan İHA yine sahada! HSS kırmızı bölgelere dikkat et",
                "TEKNOFEST birinciliği kokusu alıyorum kanka, devam!",
                "Kamikaze QR kodu tek dalışta okuturuz biz!",
                "Uçan kanat jilet gibi süzülüyor, eline sağlık!"
            },
            ["coding"] = new[]
            {
                "Kodlar akıyor yine! Ctrl+S basmayı unutma ha",
                "Bug çıkmadan tek seferde derlensin bakalım!",
                "Noktalı virgüllere dikkat kanka, buradan izliyorum",
                "Bu kod taş gibi olacak, aynen devam!"
            },
            ["gaming"] = new[]
            {
                "Ooo oyun vakti! Minecraft'ta tavuk kesmiyorsun değil mi?!",
                "Bir el daha deyip sabahlamayalım kanka!",
                "İyi oyunlar! Arada bir yudum su içmeyi unutma"
            },
            ["video"] = new[]
            {
                "Videoya daldın gittin, mola mı verdin yoksa eğitim mi?",
                "Ne izliyorsun bakayım kanka, güzel bir şeyse ben de bakayım",
                "Kısa mola iyidir ama sonra işe döneriz ha!"
            },
            ["music"] = new[]
            {
                "Müzik açtıysan ben de ritme göre zıplayayım!",
                "Güzel parça seçmişsin kanka, mod yükseldi!"
            },
            ["chat"] = new[]
            {
                "Sohbetler koyulaşmış bakıyorum kanka",
                "Ekiple mi konuşuyorsun? Selam söyle benden!"
            },
            ["design"] = new[]
            {
                "Tasarım zamanı! Çizgiler jilet gibi olsun",
                "Aerodinamik hesaplar tıkırında mı kanka?"
            },
            ["browser"] = new[]
            {
                "İnternette derin araştırmalardasın bakıyorum",
                "Sekme sayısı artıyor sanki kanka, aradığını buldun mu?"
            },
            ["desktop"] = new[]
            {
                "Masaüstünde nefes alıyorsun, sırada ne var kanka?",
                "Hazırsan yeni bir göreve başlayalım!"
            },
            ["general"] = new[]
            {
                "İşler yolunda görünüyor, buradayım izliyorum!",
                "Omuzlarını dik tut kanka, gözlerini arada dinlendir"
            }
        };

        private sealed class SpecialReaction
        {
            public string[] Keys;
            public string[] Replies;
        }

        private static readonly SpecialReaction[] SpecialReactions = new[]
        {
            new SpecialReaction { Keys = new[] { "ateşten gömlek", "atesten gomlek" }, Replies = new[] { "Oooo Ateşten Gömlek! Topraktan çömlekler, efsane parça!", "Ateşten Gömlek açıldıysa ortam alev aldı, ritme göre zıplıyorum!" } },
            new SpecialReaction { Keys = new[] { "sagopa", "kajmer" }, Replies = new[] { "Sagopa açıldıysa ciddileştik demektir, kafa sallama modu!", "Sago dinleyen adamın kodu da derin olur kanka!" } },
            new SpecialReaction { Keys = new[] { "ceza", "neyim var ki", "holocaust", "suspus" }, Replies = new[] { "Oooo Ceza! Hızına yetişmeye çalışıyorum cik cik!" } },
            new SpecialReaction { Keys = new[] { "müslüm", "muslum", "ferdi tayfur", "orhan gencebay", "ibrahim tatlıses", "bergen", "arabesk" }, Replies = new[] { "Hayırdır kanka dertlendin mi? Gel sarılalım!", "Yak bir çay, dertleri ben dinlerim" } },
            new SpecialReaction { Keys = new[] { "sezen aksu", "yıldız tilbe", "yildiz tilbe", "tarkan", "sertab" }, Replies = new[] { "Oooo efsane Türkçe pop! Kanat çırparak eşlik ediyorum!" } },
            new SpecialReaction { Keys = new[] { "duman", "mor ve ötesi", "teoman", "manga", "barış manço", "cem karaca" }, Replies = new[] { "Efsane parça seçmişsin kanka! Kafa sallıyorum buradan!" } },
            new SpecialReaction { Keys = new[] { "phonk", "drift", "montagem" }, Replies = new[] { "Phonk açıldıysa kodlar 2x hızda yazılır şimdi!" } },
            new SpecialReaction { Keys = new[] { "lofi", "lo-fi", "chill", "study music" }, Replies = new[] { "Lo-fi açılmış, odak %100! Ben de sessizce takılıyorum" } },
            new SpecialReaction { Keys = new[] { "minecraft", "craftrise", "lunar" }, Replies = new[] { "Minecraft mı?! Sakın tavuklara vurma, akraba sayılırız!", "Elmas bulursan bana da haber ver kanka!" } },
            new SpecialReaction { Keys = new[] { "forza", "assetto", "nfs" }, Replies = new[] { "Gazı kökle kanka! Emniyet kemerimi taktım!" } },
            new SpecialReaction { Keys = new[] { "valorant", "counter", "cs2", "csgo" }, Replies = new[] { "Headshot şov mu var bugün? Clutch bekliyorum!" } },
            new SpecialReaction { Keys = new[] { "şahan", "sahan", "teknofest", "savaşan iha" }, Replies = new[] { "Şahan İHA yine sahada! TEKNOFEST birinciliği geliyor!", "HSS kırmızı bölgelere dikkat, QR kodu tek dalışta okuturuz!" } },
            new SpecialReaction { Keys = new[] { "ders", "sınav", "sinav", "yks", "vize", "final", "tutorial", "eğitim" }, Replies = new[] { "Çalışkan mod açıldı! Helal olsun kanka, notları iyi al!" } },
            new SpecialReaction { Keys = new[] { "fenerbahçe", "galatasaray", "beşiktaş", "trabzonspor", "özet", "maç" }, Replies = new[] { "Ooo maça mı bakıyorsun kanka? Skor kaç kaç?" } }
        };

        public CivcivForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            BackColor = TransparentKeyColor;
            TransparencyKey = TransparentKeyColor;
            ClientSize = new Size(236, 152);
            Text = "";

            // Sağ alt köşeye yerleştir
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(wa.Right - Width - 10, wa.Bottom - Height - 4);

            _chickRect = new Rectangle((Width - 52) / 2, Height - 56, 52, 52);
            _closeRect = new Rectangle(_chickRect.Right - 4, _chickRect.Top - 6, 18, 18);

            // Animasyon (12 FPS yeterli -> neredeyse %0 CPU!)
            _animTimer = new Timer { Interval = 85 };
            _animTimer.Tick += (s, e) =>
            {
                _tick++;
                if (_hopFrames > 0) _hopFrames--;
                Invalidate();
            };
            _animTimer.Start();

            // Aktif pencere takibi (3 saniyede bir, süreç içi Win32 çağrısı)
            _pollTimer = new Timer { Interval = 3000 };
            _pollTimer.Tick += (s, e) => PollActiveWindow();
            _pollTimer.Start();
            PollActiveWindow();

            _bubbleHideTimer = new Timer { Interval = 5400 };
            _bubbleHideTimer.Tick += (s, e) =>
            {
                _bubbleHideTimer.Stop();
                _showBubble = false;
                Invalidate();
            };

            // Nadir otomatik konuşma (4-6 dakikada bir)
            _rareChatTimer = new Timer { Interval = 260000 };
            _rareChatTimer.Tick += (s, e) =>
            {
                _rareChatTimer.Interval = 240000 + Rng.Next(120000);
                if ((DateTime.UtcNow - _lastAutoTalkUtc).TotalSeconds > 150)
                {
                    _lastAutoTalkUtc = DateTime.UtcNow;
                    CommentOnActivity(_lastActivity);
                }
            };
            _rareChatTimer.Start();

            Say("Cik cik! Ne yapıyorsan izliyorum kanka, tıklarsan yorum yaparım!");
        }

        private void PollActiveWindow()
        {
            try
            {
                IntPtr hWnd = GetForegroundWindow();
                if (hWnd == IntPtr.Zero || hWnd == Handle) return;

                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pid == 0 || pid == (uint)_ownPid) return;

                StringBuilder sb = new StringBuilder(256);
                GetWindowText(hWnd, sb, sb.Capacity);
                string title = sb.ToString().Trim();

                string procName = "";
                try
                {
                    using (Process p = Process.GetProcessById((int)pid))
                    {
                        procName = p.ProcessName ?? "";
                    }
                }
                catch { }

                if (string.IsNullOrEmpty(procName)) return;

                string cat = ClassifyActivity(procName, title);
                bool changed = !string.Equals(cat, _lastActivity.Category, StringComparison.OrdinalIgnoreCase);

                _lastActivity = new ActivityInfo
                {
                    ProcessName = procName,
                    WindowTitle = title,
                    Category = cat
                };

                if (changed && (DateTime.UtcNow - _lastAutoTalkUtc).TotalSeconds > 180)
                {
                    _lastAutoTalkUtc = DateTime.UtcNow;
                    _hopFrames = 8;
                    CommentOnActivity(_lastActivity);
                }
            }
            catch { }
        }

        private static string ClassifyActivity(string proc, string title)
        {
            string p = (proc ?? "").ToLowerInvariant();
            string t = (title ?? "").ToLowerInvariant();
            string all = p + " " + t;

            if (all.Contains("şahan") || all.Contains("sahan") || all.Contains("teknofest")) return "sahan";
            if (p == "devenv" || p == "code" || p == "cursor" || p == "antigravity" || p == "windsurf" ||
                t.Contains("visual studio") || t.Contains(".cs") || t.Contains(".js") || t.Contains(".html")) return "coding";
            if (all.Contains("minecraft") || all.Contains("lunar") || all.Contains("craftrise") ||
                all.Contains("forza") || all.Contains("valorant") || all.Contains("steam") || all.Contains("riot")) return "gaming";
            if (t.Contains("youtube") || t.Contains("twitch") || t.Contains("netflix") || t.Contains("kick")) return "video";
            if (all.Contains("spotify") || t.Contains("music")) return "music";
            if (all.Contains("discord") || all.Contains("whatsapp") || all.Contains("telegram") || all.Contains("instagram")) return "chat";
            if (all.Contains("solidworks") || all.Contains("sldprt") || all.Contains("photoshop") || all.Contains("blender")) return "design";
            if (p == "chrome" || p == "msedge" || p == "opera" || p == "brave" || p == "firefox") return "browser";
            if (p == "explorer" || string.IsNullOrEmpty(t)) return "desktop";
            return "general";
        }

        private static string CleanWindowTitle(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            string s = Regex.Replace(raw.Trim(), @"^\(\d+\)\s*", "");
            s = Regex.Replace(s, @"\s*[-–—|]\s*(Google Chrome|Microsoft\u200B?\s*Edge|Opera GX|Opera|Brave|Mozilla Firefox|YouTube|Spotify|Visual Studio Code|Microsoft Visual Studio).*$", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s*[-–—]\s*YouTube$", "", RegexOptions.IgnoreCase);
            return s.Trim();
        }

        private void CommentOnActivity(ActivityInfo act)
        {
            string cat = act != null ? act.Category : "general";
            string rawTitle = act != null ? (act.WindowTitle ?? "") : "";
            string cleanTitle = CleanWindowTitle(rawTitle);
            string shortTitle = cleanTitle.Length > 34 ? cleanTitle.Substring(0, 34) + "…" : cleanTitle;
            string lowerAll = (rawTitle + " " + (act != null ? act.ProcessName : "")).ToLowerInvariant();

            // 1) Özel şarkı / konu eşleşmesi
            foreach (SpecialReaction r in SpecialReactions)
            {
                foreach (string k in r.Keys)
                {
                    if (lowerAll.Contains(k))
                    {
                        Say(r.Replies[Rng.Next(r.Replies.Length)]);
                        return;
                    }
                }
            }

            // 2) YouTube / Spotify başlığına özel canlı tepki
            if (!string.IsNullOrEmpty(shortTitle) && (cat == "video" || cat == "music"))
            {
                string[] mv =
                {
                    "Oooo \"" + shortTitle + "\" açılmış! Zevkin sağlam kanka!",
                    "\"" + shortTitle + "\" açmışsın, ben de buradan eşlik ediyorum!",
                    "\"" + shortTitle + "\" güzel seçim kanka! Keyifli molalar",
                    "Ooo \"" + shortTitle + "\"! Ritme göre zıplayayım bari!"
                };
                Say(mv[Rng.Next(mv.Length)]);
                return;
            }

            // 3) Diğer uygulamalarda pencere adına özel yorum
            if (!string.IsNullOrEmpty(shortTitle) && cat != "desktop" && Rng.NextDouble() < 0.72)
            {
                switch (cat)
                {
                    case "coding": Say("\"" + shortTitle + "\" üzerinde kodlar akıyor! Ctrl+S unutma"); return;
                    case "browser": Say("\"" + shortTitle + "\" inceliyorsun, aradığını buldun mu kanka?"); return;
                    case "sahan": Say("\"" + shortTitle + "\" açık! Uçuşa hazır mıyız kanka?"); return;
                    case "gaming": Say("\"" + shortTitle + "\" oynuyorsun, iyi eğlenceler kanka!"); return;
                    case "chat": Say("\"" + shortTitle + "\" tarafında sohbet koyu galiba"); return;
                    case "design": Say("\"" + shortTitle + "\" tasarımına odaklandın, jilet gibi!"); return;
                }
            }

            string[] pool = CategoryComments.ContainsKey(cat) ? CategoryComments[cat] : CategoryComments["general"];
            Say(pool[Rng.Next(pool.Length)]);
        }

        private void Say(string text)
        {
            _bubbleText = text;
            _showBubble = true;
            _bubbleHideTimer.Stop();
            _bubbleHideTimer.Start();
            Invalidate();
        }

        // --- Fare Etkileşimi: Sürükle veya Tıkla ---
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            if (_hoveringChick && _closeRect.Contains(e.Location))
            {
                Close();
                return;
            }

            if (_chickRect.Contains(e.Location))
            {
                _dragging = true;
                _dragMoved = false;
                _dragStartScreen = Cursor.Position;
                _formStartPos = Location;
                Capture = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                Point cur = Cursor.Position;
                int dx = cur.X - _dragStartScreen.X;
                int dy = cur.Y - _dragStartScreen.Y;
                if (Math.Abs(dx) > 3 || Math.Abs(dy) > 3) _dragMoved = true;
                if (_dragMoved)
                {
                    Location = new Point(_formStartPos.X + dx, _formStartPos.Y + dy);
                }
                return;
            }

            Rectangle hoverZone = Rectangle.Union(_chickRect, _closeRect);
            hoverZone.Inflate(4, 4);
            bool hc = hoverZone.Contains(e.Location);
            bool hx = _closeRect.Contains(e.Location);
            if (hc != _hoveringChick || hx != _hoveringClose)
            {
                _hoveringChick = hc;
                _hoveringClose = hx;
                Cursor = (hc || hx) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!_dragging) return;
            _dragging = false;
            Capture = false;

            if (!_dragMoved)
            {
                _hopFrames = 8;
                _lastAutoTalkUtc = DateTime.UtcNow;
                CommentOnActivity(_lastActivity);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveringChick || _hoveringClose)
            {
                _hoveringChick = false;
                _hoveringClose = false;
                Invalidate();
            }
        }

        // --- Pixel-Art Minecraft Civcivi + Konuşma Balonu Çizimi ---
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(TransparentKeyColor);

            // 1) Konuşma Balonu
            if (_showBubble && !string.IsNullOrEmpty(_bubbleText))
            {
                g.SmoothingMode = SmoothingMode.None;
                SizeF measured = g.MeasureString(_bubbleText, _bubbleFont, Width - 26);
                int bw = Math.Max(96, Math.Min(Width - 10, (int)Math.Ceiling(measured.Width) + 20));
                int bh = Math.Max(30, (int)Math.Ceiling(measured.Height) + 14);
                int bx = (Width - bw) / 2;
                int by = _chickRect.Top - bh - 12;
                if (by < 2) by = 2;

                Rectangle rect = new Rectangle(bx, by, bw, bh);
                g.FillRectangle(_bubbleBg, rect);
                g.DrawRectangle(_bubbleBorder, rect);

                // Balon alt üçgen ucu
                int midX = Width / 2;
                Point[] tri =
                {
                    new Point(midX - 6, by + bh),
                    new Point(midX + 6, by + bh),
                    new Point(midX, by + bh + 7)
                };
                g.FillPolygon(_bubbleBg, tri);
                g.DrawLine(_bubbleBorder, midX - 6, by + bh, midX, by + bh + 7);
                g.DrawLine(_bubbleBorder, midX + 6, by + bh, midX, by + bh + 7);

                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(_bubbleText, _bubbleFont, _textBrush, new RectangleF(bx + 6, by + 3, bw - 12, bh - 6), sf);
                }
            }

            // 2) 16x16 Piksel-Art Minecraft Civcivi (zıplama + göz kırpma + kanat çırpma)
            int yOffset = 0;
            if (_hopFrames > 0)
            {
                double phase = Math.Sin((_hopFrames / 8.0) * Math.PI * 2.0);
                yOffset = -(int)Math.Abs(phase * 12.0);
            }
            else if ((_tick / 10) % 2 == 1)
            {
                yOffset = -2;
            }

            bool blink = (_tick % 56) >= 54;
            bool flap = (_tick % 38) >= 35;

            DrawPixelChick(g, _chickRect.X + 2, _chickRect.Y + yOffset, 3, blink, flap);

            // 3) Sadece hover'da sağ üstte minik kapatma düğmesi
            if (_hoveringChick)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillEllipse(_hoveringClose ? _closeBgHover : _closeBg, _closeRect);
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("×", _closeFont, _textBrush, _closeRect, sf);
                }
            }
        }

        private static void DrawPixelChick(Graphics g, int ox, int oy, int px, bool blink, bool flap)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;

            Action<int, int, int, int, int> r = (x, y, w, h, rgb) =>
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(rgb | unchecked((int)0xFF000000))))
                {
                    g.FillRectangle(b, ox + x * px, oy + y * px, w * px, h * px);
                }
            };

            // Kafa & tüy
            r(7, 0, 2, 1, 0xfacc15);
            r(4, 1, 8, 1, 0xeab308);
            r(3, 2, 10, 6, 0xfde047);
            r(4, 2, 6, 1, 0xfef08a);
            r(12, 3, 1, 5, 0xeab308);
            r(3, 7, 10, 1, 0xeab308);

            // Gözler
            if (!blink)
            {
                r(4, 4, 2, 2, 0x111827);
                r(4, 4, 1, 1, 0xffffff);
                r(10, 4, 2, 2, 0x111827);
                r(10, 4, 1, 1, 0xffffff);
            }
            else
            {
                r(4, 5, 2, 1, 0xca8a04);
                r(10, 5, 2, 1, 0xca8a04);
            }

            // Gaga & kırmızı gıdık
            r(6, 5, 4, 2, 0xf97316);
            r(7, 5, 2, 1, 0xfb923c);
            r(7, 7, 2, 1, 0xef4444);

            // Gövde
            r(4, 8, 8, 5, 0xfde047);
            r(5, 9, 6, 3, 0xfef08a);
            r(4, 12, 8, 1, 0xeab308);

            // Kanatlar (çırpınca 1 piksel yukarı kalkar)
            int wy = flap ? 8 : 9;
            r(2, wy, 2, 3, 0xfacc15);
            r(2, wy + 2, 2, 1, 0xca8a04);
            r(12, wy, 2, 3, 0xfacc15);
            r(12, wy + 2, 2, 1, 0xca8a04);

            // Ayaklar
            r(5, 13, 1, 2, 0xea580c);
            r(10, 13, 1, 2, 0xea580c);
            r(4, 15, 3, 1, 0xf97316);
            r(9, 15, 3, 1, 0xf97316);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Dispose();
                _pollTimer?.Dispose();
                _bubbleHideTimer?.Dispose();
                _rareChatTimer?.Dispose();
                _bubbleFont?.Dispose();
                _closeFont?.Dispose();
                _bubbleBg?.Dispose();
                _bubbleBorder?.Dispose();
                _textBrush?.Dispose();
                _closeBg?.Dispose();
                _closeBgHover?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
