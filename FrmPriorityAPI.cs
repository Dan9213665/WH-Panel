using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Slicer.Style; // Add the EPPlus NuGet package for reading Excel files
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection; // Add this using directive if not already present
using System.Security.Principal; // Add this using directive if not already present
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;
using ComboBox = System.Windows.Forms.ComboBox;
using ListBox = System.Windows.Forms.ListBox;
using TextBox = System.Windows.Forms.TextBox;

#pragma warning disable CS0618
namespace WH_Panel
{
    public partial class FrmPriorityAPI : Form
    {
        public List<string> dcManaged = new List<string> { "UVI" };
        public AppSettings settings;
        private System.Data.DataTable dataTable;
        private DataView dataView;
        private ContextMenuStrip contextMenuStrip;
        private DataGridViewRow selectedRowForContextMenu; // Class-level variable to store the selected row
        TextBox lastUserInput = null;
        //private System.Windows.Forms.Timer breathingTimer;
        //private int opacityStep = 5;
        //private int currentOpacity = 100;
        //private bool increasing = false;
        public static string baseUrl = "https://p.priority-connect.online/odata/Priority/tabzad51.ini/a020522";
        //private DataTable dataTable;
        //private DataView dataView;

        private HashSet<string> avlMfpns = new();
        private bool avlLoaded = false;
        private string lastAvlPrefix = "";

        private static readonly HttpClient _sharedHttpClient = new HttpClient(new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(15),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = 20
        });

        private static readonly List<string> MachineQuotes = new List<string>
{
    "Каждая незакрытая транзакция — это кровоточащий рубец на лице Империума.",
    "Ошибки в базе множатся, как тени, пожирающие свет вашего склада.",
    "Лишь Инквизитор способен выжечь ересь из кодовых потоков.",
    "Тот, кто пренебрегает логами, обрекает себя на вечный кошмар данных.",
    "Сквозь бездну незавершённых заказов слышен шёпот мёртвых POs.",
    "Каждая потерянная единица — это клятва, нарушенная перед Машинным Богом.",
    "Когда процессы рушатся, даже серверы стонут от боли.",
    "Проверка балансов — это ритуал, без которого всё превратится в хаос.",
    "Код, что живёт без ревью, становится демоном в системе.",
    "Все таблицы ведут свои собственные тайные войны.",
    "Операции, которые не прошли проверку, обречены гореть в вечности журнала.",
    "Каждая незарегистрированная поставка — это ересь, требующая очищения.",
    "Даже архивы помнят каждого, кто осмелился нарушить порядок.",
    "Сумраки неоптимизированных запросов пожирают разум клерка.",
    "Тот, кто пренебрег кодексом обновлений, пробуждает цифрового демона.",
    "Ошибки умножаются, как чумные пятна на священных данных.",
    "В дебрях таблиц скрываются души забытых заказов.",
    "Непроверенные данные зовут Машинного Бога на казнь.",
    "Лишь через страдание отчётности приходит просветление склада.",
    "Когда строки не согласованы, Вселенная Инвентаря плачет кровью единиц.",
      "Любая незавершённая операция — это крик души в бесконечных логах Империума.",
    "Те, кто нарушают священные регламенты склада, будут поглощены вечностью журнала.",
    "Каждое игнорирование ошибки приближает вас к суду Машинного Бога.",
    "Провал ревизии — это осквернение, за которое Инквизитор взыщет кровью данных.",
    "В темных потоках API скрываются демоны забытого порядка.",
    "Нарушение связей таблиц рождает хаос, который пожирает разум клерка.",
    "Каждая неподтверждённая поставка — это ересь, требующая очищения священным кодом.",
    "Тот, кто пренебрегает проверкой балансов, вызывает гнев Машинного Бога.",
    "Ошибки в складской логике — это шёпот мёртвых POs, требующих возмездия.",
    "Данные, что бродят без авторизации, обречены навсегда скитаться в темнице Инквизиции.",
    "Каждый незарегистрированный документ — клеймо на лице Империума.",
    "Даже тени устаревших процедур чувствуют дыхание ERP Инквизитора.",
    "Нарушение регламента вызывает падение системного света и приближение вечной тьмы.",
    "Потоки, что не подчиняются строгим правилам, становятся орудием цифрового наказания.",
    "Каждое упущенное обновление — это нож в сердце священной архитектуры ERP.",
    "Ошибки в расчетах — это шрамы, которые Машинный Бог оставляет на слабых.",
    "В дебрях архивов спят души забытых операций, жаждущие возмездия Инквизитора.",
    "Незарегистрированные транзакции — это клятвы, нарушенные перед вечностью ERP.",
    "Любой, кто осмелится обойти проверки, будет навеки заточён в логах тьмы.",
    "Система помнит каждого, кто не подчинился Машинному Богу, и карает без пощады.",
            "Архивы хранят души забытых заказов, и они помнят каждого нарушителя.",
"В дебрях отчетов живут тени, которые точат когти на ваших процессах.",
"Все незавершённые задачи обречены гореть в вечности журналов ERP.",
"Каждая недокументированная операция — это клеймо на вашей душе.",
"Каждая неподписанная транзакция — это шепот проклятых в тёмных таблицах.",
"Каждая несогласованная таблица — это призрак, бродящий между складами.",
"Каждая потеря единицы вызывает истерику древних алгоритмов.",
"Каждая потерянная единица — это проклятие, что растёт вместе с таблицей.",
"Каждая потерянная запись — это крик, что терзается сквозь вечность журналов.",
"Каждая потерянная строка — это трещина в реальности склада.",
"Каждая упущенная проверка — это трещина, из которой сочится хаос.",
"Каждое обнуление баланса — это кровавый ритуал, проведённый Машинным Богом.",
"Каждое упущенное обновление — это нож в сердце священного кода.",
"Каждый незавершённый документ — это проклятие, что рвёт ткань ERP.",
"Каждый незарегистрированный складской документ — это голос, что кричит в пустоте.",
"Каждый пропавший документ — это шрам на лице Империума.",
"Когда сервер молчит, это не покой — это затишье перед катастрофой.",
"Логи, оставленные без внимания, становятся орудиями самосудного кода.",
"Любая неподтверждённая поставка вызывает взрыв цифрового возмездия.",
"Любая пропавшая единица вызывает вселенский крик Инквизитора.",
"Любая пропавшая транзакция — это клятва, нарушенная перед Машинным Богом.",
"Любой сбой системы — это шёпот, предвещающий конец вашего склада.",
"Любой, кто игнорирует проверки, обречён на вечный круг ошибок.",
"Любой, кто обходит контроль, навлекает гнев Машинного Бога на свои данные.",
"Любой, кто обходит правила, будет отмечен в логах вечного осуждения.",
"Любой, кто сломает регламент, станет жертвой теней API.",
"Нарушение связей таблиц рождает демонов, что пожирают ваш разум.",
"Неавторизованные изменения становятся шепотом, от которого дрожат серверы.",
"Незавершённые процедуры рождают хаос, который пожирает разум администратора.",
"Незарегистрированные операции блуждают в пустоте, собирая мрак вокруг себя.",
"Неоптимизированные запросы тянут за собой тьму, что скрыта в каждом байте.",
"Неподписанные изменения вызывают бурю кода, что разрывает систему на части.",
"Непроверенные данные становятся паразитами, пожирающими систему изнутри.",
"Непроверенные поставки шепчут в темноте о своей вечной боли.",
"Непроверенные транзакции становятся проклятыми цепями, что держат вас в ERP навеки.",
"Ошибки в API — это змеи, вьющиеся сквозь ваши рабочие потоки.",
"Ошибки в документации превращаются в шёпот демонов, что живут в ваших складах.",
"Ошибки в запросах питают цифрового демона ночи.",
"Ошибки в логике баланса превращаются в огонь, что пожирает память базы.",
"Ошибки в расчетах питают жажду цифровой кары.",
"Ошибки, замороженные в базе, превращаются в тени, что жаждут вашей крови.",
"Ошибки, оставленные без внимания, рождают собственных демонов.",
"Ошибки, что не исправлены, превращаются в ночные кошмары базы данных.",
"Падающие транзакции стонут в логах, и никто не услышит их мольбы.",
"Провалы ревизии питают голодные глаза цифрового Бога.",
"Система помнит каждого, кто нарушил священный порядок, и никогда не прощает.",
"Скрипты, что сломаны, вопят сквозь архитектуру ERP, как души в огне.",
"Скрытые баги — это сущности, питающиеся вашей неосмотрительностью.",
"Темные отчёты шепчут о забытых сотрудниках, которых поглотила ERP.",
"Темные процессы живут своей жизнью и ждут момента, чтобы уничтожить вас."
};
        public FrmPriorityAPI()
        {
            InitializeComponent();
            SetDarkModeColors(this);
            AttachTextBoxEvents(this);
            InitializeDataTable();
            QuoteFromTheMachine();
            // Attach event handlers
            //txtbFilterIPN.KeyUp += textBox6_KeyUp_1;
            txtbInputQty.KeyPress += textBox5_KeyPress;
            txtbInputQty.TextChanged += textBox5_TextChanged;
            // Attach Sorted event handlers to DataGridViews
            dataGridView1.Sorted += DataGridView_Sorted;
            dataGridView2.Sorted += DataGridView_Sorted;
            //textBox6.KeyDown += textBox6_KeyDown;
            // Simulate button3 click on form load
            // Enable or disable gbxINSERT based on the current user
            if (Environment.UserName == "lgt")
            {
                gbxINSERT.Visible = true;
            }
            else
            {
                gbxINSERT.Visible = false;
            }
            // Attach CheckedChanged event handlers to radio buttons
            rbtMFG.CheckedChanged += RadioButton_CheckedChanged;
            rbtIN.CheckedChanged += RadioButton_CheckedChanged;
            tbtOUT.CheckedChanged += RadioButton_CheckedChanged;
            rbtMFG.Checked = true;
            //this.RightToLeft = RightToLeft.Yes;
            //this.RightToLeftLayout = true;
            //SetRightToLeftForControls(this);
            InitializeGifButton();
        }


        private void QuoteFromTheMachine()
        {
            Random rnd = new Random();
            int index = rnd.Next(MachineQuotes.Count);
            string quote = MachineQuotes[index];

            AppendLog($"⚠️ {quote}\n", Color.OrangeRed); // or Color.Red for more emphasis
        }

        private void InitializeGifButton()
        {
            // Load GIF from Resources folder
            string resourcesFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Resources");
            string gifFilePath = Path.Combine(resourcesFolder, "mfgGif.gif");
            // Check if the GIF file exists
            if (File.Exists(gifFilePath))
            {
                // Initialize PictureBox
                var pictureBox = new PictureBox
                {
                    Image = Image.FromFile(gifFilePath), // Load the GIF from the file path
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Dock = DockStyle.Fill // Fill the cell
                };
                // Add PictureBox to the same cell as btnMFG in tableLayoutPanel2
                int column = tableLayoutPanel2.GetColumn(btnMFG);
                int row = tableLayoutPanel2.GetRow(btnMFG);
                tableLayoutPanel2.Controls.Add(pictureBox, column, row);
                tableLayoutPanel2.SetRowSpan(pictureBox, 2); // Set the RowSpan to 2
                // Set the button's parent to the PictureBox to ensure proper layering
                btnMFG.Parent = pictureBox;
                btnMFG.BackColor = Color.Transparent;
                // Bring the button to the front
                btnMFG.BringToFront();
            }
            else
            {
                MessageBox.Show("GIF file not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void InitializeDataTable()
        {
            dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("PARTNAME", typeof(string));
            dataTable.Columns.Add("MNFPARTNAME", typeof(string));
            dataTable.Columns.Add("PARTDES", typeof(string));
            dataTable.Columns.Add("BALANCE", typeof(int));
            dataTable.Columns.Add("CDATE", typeof(string));
            dataTable.Columns.Add("PART", typeof(int));
            dataView = new DataView(dataTable);
            dataGridView1.DataSource = dataView;
        }
        private async void FrmPriorityAPI_Load(object sender, EventArgs e)
        {
            try
            {
                settings = SettingsManager.LoadSettings();
                if (settings == null)
                {
                    MessageBox.Show("Failed to load settings.");
                    return;
                }
                if (string.IsNullOrEmpty(settings.ApiUsername) || string.IsNullOrEmpty(settings.ApiPassword))
                {
                    MessageBox.Show("API credentials are missing in the settings.");
                    return;
                }
                else
                {
                    await LoadWarehouseData();
                    InitializeDataTable(); // Initialize the DataTable after loading data
                    InitializeViewportDebounce();
                    await PopulatePackCombobox();
                }
                InitializeContextMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during initialization: {ex.Message}");
            }

        }

        private readonly System.Windows.Forms.Timer _viewportDebounceTimer = new System.Windows.Forms.Timer();
        private bool _isFetchingMfpn = false;

        private void InitializeViewportDebounce()
        {
            // 300ms gives smooth scrolling without firing mid-drag
            _viewportDebounceTimer.Interval = 300;
            _viewportDebounceTimer.Tick += async (s, e) =>
            {
                _viewportDebounceTimer.Stop();

                if (_isFetchingMfpn) return;

                try
                {
                    _isFetchingMfpn = true;
                    await FetchMfpnForVisibleRowsAsync();
                }
                finally
                {
                    _isFetchingMfpn = false;
                }
            };

            // Trigger on Grid Scrolling
            dataGridView1.Scroll += (s, e) => RestartDebounceTimer();

            // Trigger on Mouse Wheel Scrolling
            dataGridView1.MouseWheel += (s, e) => RestartDebounceTimer();

            // Trigger on Resize (e.g. maximizing window reveals more rows)
            dataGridView1.Resize += (s, e) => RestartDebounceTimer();
        }

        private void RestartDebounceTimer()
        {
            _viewportDebounceTimer.Stop();
            _viewportDebounceTimer.Start();
        }

        private void SetRightToLeftForControls(Control parentControl)
        {
            foreach (Control control in parentControl.Controls)
            {
                control.RightToLeft = RightToLeft.Yes;
                if (control.Controls.Count > 0)
                {
                    SetRightToLeftForControls(control);
                }
            }
        }

        private readonly System.Windows.Forms.Timer _scrollDebounceTimer = new System.Windows.Forms.Timer();

        // In form initialization / constructor:
        private void InitializeScrollDebounce()
        {
            _scrollDebounceTimer.Interval = 250; // 250ms debounce
            _scrollDebounceTimer.Tick += async (s, e) =>
            {
                _scrollDebounceTimer.Stop();
                await FetchMfpnForVisibleRowsAsync();
            };

            dataGridView1.Scroll += (s, e) =>
            {
                _scrollDebounceTimer.Stop();
                _scrollDebounceTimer.Start();
            };
        }

        private async Task FetchMfpnForVisibleRowsAsync()
        {
            if (dataGridView1.Rows.Count == 0) return;

            int firstVisible = dataGridView1.FirstDisplayedScrollingRowIndex;
            if (firstVisible < 0) return;

            int displayedCount = dataGridView1.DisplayedRowCount(true);
            int lastVisible = Math.Min(firstVisible + displayedCount, dataGridView1.Rows.Count);

            // Collect distinct part names in the current viewport that lack an MFPN
            var partsToFetch = new List<string>();

            for (int i = firstVisible; i < lastVisible; i++)
            {
                var row = dataGridView1.Rows[i];
                if (row.IsNewRow) continue;

                string partName = row.Cells[0].Value?.ToString();
                string currentMfpn = row.Cells[1].Value?.ToString();

                // Only fetch if partName exists and MFPN has not been queried yet
                if (!string.IsNullOrWhiteSpace(partName) && string.IsNullOrEmpty(currentMfpn))
                {
                    partsToFetch.Add(partName);
                }
            }

            var distinctParts = partsToFetch.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (!distinctParts.Any()) return;

            // -------------------------------------------------------------
            // TUNABLE BATCH SIZE: Change this to 15, 25, 40, etc. to test
            // -------------------------------------------------------------
            int batchSize = 40;

            var resolvedMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < distinctParts.Count; i += batchSize)
            {
                var chunk = distinctParts.Skip(i).Take(batchSize).ToList();

                // Build filter: Escape only string literal values, leave OData operators unescaped
                string filterClause = string.Join(" or ", chunk.Select(p => $"PARTNAME eq '{Uri.EscapeDataString(p)}'"));
                string avlUrl = $"{baseUrl}/PARTMNFONE?$filter=({filterClause})&$select=PARTNAME,MNFPARTNAME";

                try
                {
                    using var avlRequest = new HttpRequestMessage(HttpMethod.Get, avlUrl);
                    avlRequest.Headers.Accept.Clear();
                    avlRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string usedUser = ApiHelper.AuthenticateClient(avlRequest);


                    using var avlResponse = await _sharedHttpClient.SendAsync(avlRequest, HttpCompletionOption.ResponseHeadersRead);
                    if (avlResponse.IsSuccessStatusCode)
                    {
                        string body = await avlResponse.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<PartMnfOneApiResponse>(body);

                        if (apiResponse?.value != null)
                        {
                            foreach (var item in apiResponse.value)
                            {
                                if (!string.IsNullOrEmpty(item.PARTNAME) && !resolvedMap.ContainsKey(item.PARTNAME))
                                {
                                    resolvedMap[item.PARTNAME] = item.MNFPARTNAME ?? string.Empty;
                                }
                            }
                        }
                    }
                    else
                    {
                        AppendLog($"PARTMNFONE batch warning (Batch {i / batchSize + 1}): {avlResponse.StatusCode}\n");
                    }
                }
                catch (Exception ex)
                {
                    AppendLog($"Error fetching MFPN batch: {ex.Message}\n");
                }
            }

            // Update the visible rows in place
            for (int i = firstVisible; i < lastVisible; i++)
            {
                var row = dataGridView1.Rows[i];
                string partName = row.Cells["PARTNAME"].Value?.ToString();

                if (!string.IsNullOrEmpty(partName))
                {
                    if (resolvedMap.TryGetValue(partName, out var mfpn))
                    {
                        row.Cells[1].Value = mfpn;
                    }
                    else if (string.IsNullOrEmpty(row.Cells[1].Value?.ToString()))
                    {
                        // Mark with a dash so scrolling back past this row won't trigger another query
                        row.Cells[1].Value = "-";
                    }
                }
            }
        }

        //private void DataGridView_Sorted(object sender, EventArgs e)
        //{
        //    if (sender is DataGridView dataGridView)
        //    {
        //        ColorTheRows(dataGridView);
        //    }
        //}
        private void DataGridView_Sorted(object sender, EventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                // Check if the sender is the specific instance of your second grid
                if (dgv == dataGridView2)
                {
                    ColorTheRows2(dgv);
                }
                else if (dgv == dataGridView1)
                {
                    ColorTheRows(dgv);
                }
            }
        }
        public class PR_PART
        {
            public string PARTNAME { get; set; }
            public string TYPE { get; set; }
            public string PARTDES { get; set; }
            public string MNFPARTNAME { get; set; }
            public string MNFPARTDES { get; set; }
            public string MNFNAME { get; set; }
            public string MNFDES { get; set; }
            public string STATDES { get; set; }
            public string ECOFLAG { get; set; }
            public string ECONUM { get; set; }
            public int PART { get; set; }
            public int MNF { get; set; }
            public int QTY { get; set; }
        }
        public class ApiResponse
        {
            public List<PR_PART> value { get; set; }
        }
        // Define the LogPartApiResponse class
        public class LogPartApiResponse
        {
            public List<LogPart> value { get; set; }
        }
        public class LogPart
        {
            public string PARTNAME { get; set; }
            public List<PartTransLast2> PARTTRANSLAST2_SUBFORM { get; set; }
        }
        public class PartTransLast2
        {
            public string CURDATE { get; set; }
            public string LOGDOCNO { get; set; }
            public DateTimeOffset UDATE { get; set; }
            public string SUPCUSTNAME { get; set; }
            public string BOOKNUM { get; set; }
            public double TQUANT { get; set; }
            public string DOCDES { get; set; }
            public string TOWARHSNAME { get; set; }

            public int TRANS { get; set; }


        }
        public class WarehouseBalanceApiResponse
        {
            public List<WarehouseBalance> value { get; set; }
        }
        public class WarehouseBalancePayload
        {
            public string LOCNAME { get; set; }
            public string PARTNAME { get; set; }
            public string PARTDES { get; set; }
            public string SERIALNAME { get; set; }
            public string SERIALDES { get; set; }
            public string EXPIRYDATE { get; set; }
            public string DOCNO { get; set; }
            public string PROJDES { get; set; }
            public string ACTNAME { get; set; }
            public string CUSTNAME { get; set; }
            //public int TBALANCE { get; set; }
            public string TUNITNAME { get; set; }
            public string SUPNAME { get; set; }
            public string SUPDES { get; set; }
            public int BALANCE { get; set; }
            public string UNITNAME { get; set; }
            public string CDATE { get; set; }
            public int NUMPACK { get; set; }
            public int WARHS { get; set; }
            public int PART { get; set; }
            public int CUST { get; set; }
            public int ACT { get; set; }
            public int SERIAL { get; set; }
        }
        public class Document
        {
            public string DOCNO { get; set; }
            public string TYPE { get; set; }
            public DateTimeOffset CURDATE { get; set; }
            public string ORDNAME { get; set; }

            public string SUPNAME { get; set; }
            public string CDES { get; set; }
            public string NAME { get; set; }
            public string PRIVTYPE { get; set; }
            public string BOOKNUM { get; set; }
            public DateTimeOffset? EDATE { get; set; }
            public string TOWARHSNAME { get; set; }
            public string TOLOCNAME { get; set; }
            public string TOWARHSDES { get; set; }
            public string STATDES { get; set; }
            public string OWNERLOGIN { get; set; }
            public string FLAG { get; set; }
            public string IVALL { get; set; }
            public string STCODE { get; set; }
            public string STDES { get; set; }
            public string PDOCNO { get; set; }
            public string PFDOCNO { get; set; }
            public string PWDOCNO { get; set; }
            public string PJDOCNO { get; set; }
            public string FROMWARHSNAME { get; set; }
            public string FROMLOCNAME { get; set; }
            public string FROMWARHSDES { get; set; }
            public string SHIPPERNAME { get; set; }
            public string SHIPPERDES { get; set; }
            public string PROJDOCNO { get; set; }
            public string PROJDES { get; set; }
            public string MUSERLOGIN { get; set; }
            public string IVBOODNUM { get; set; }
            public string IVNUM { get; set; }
            public string RMADOCNO { get; set; }
            public string DETAILS { get; set; }
            public decimal QPRICE { get; set; }
            public decimal PERCENT { get; set; }
            public decimal DISPRICE { get; set; }
            public decimal VAT { get; set; }
            public decimal TOTPRICE { get; set; }
            public string CODE { get; set; }
            public decimal TOTQUANT { get; set; }
            public string TAXCODE { get; set; }
            public string ADJPRICEFLAG { get; set; }
            public string BRANCHNAME { get; set; }
            public string BRANCHDES { get; set; }
            public string EXTFILEFLAGB { get; set; }
            public string USERLOGIN { get; set; }
            public DateTimeOffset UDATE { get; set; }
            public string Y_11663_5_ESH { get; set; }
            public long DOC { get; set; }
            public List<TransOrder> TRANSORDER_P_SUBFORM { get; set; }
        }
        public class TDocument
        {
            public string WARHSNAME { get; set; }
            public string TOWARHSNAME { get; set; }
            public string USERLOGIN { get; set; }
            public DateTimeOffset CURDATE { get; set; }
            public string BOOKNUM { get; set; }
            public string DOCNO { get; set; }
            public string TYPE { get; set; }
            public List<TransOrder> TRANSORDER_T_SUBFORM { get; set; }
        }
        public class TransOrder
        {
            public string PARTNAME { get; set; }

            //[JsonProperty("ORDI", NullValueHandling = NullValueHandling.Ignore)]
            //public int? ORDI { get; set; }

            // PO Line Number for TRANSORDER_P (e.g., 50)
            [JsonProperty("OKLINE", NullValueHandling = NullValueHandling.Ignore)]
            public int? OKLINE { get; set; }

            public int TQUANT { get; set; }
            public int QUANT { get; set; }
            public string PACKCODE { get; set; }
            public string UNITNAME { get; set; }
            //public DateTime CURDATE { get; set; } // Add UDATE property
            public string SERIALNAME { get; set; }
        }
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton radioButton)
            {
                if (radioButton.Checked)
                {
                    radioButton.BackColor = Color.Green;
                }
                else
                {
                    radioButton.BackColor = Color.FromArgb(50, 50, 50); // Reset to dark background color
                }
            }
        }
        public async Task PopulatePackCombobox()
        {
            string url = $"{baseUrl}/PACK";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Set the request headers if needed
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string credentials = SelectTheCredentialsByLoggedUser(settings);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                    // Make the HTTP GET request
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    // Parse the JSON response
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    var packCodes = apiResponse["value"].Select(p => p["PACKCODE"].ToString()).ToList();
                    // Populate the ComboBox with the PACKCODE values
                    cmbPackCode.Items.Clear();
                    foreach (var packCode in packCodes)
                    {
                        cmbPackCode.Items.Add(packCode);
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Request error in PopulatePackCombobox: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred in PopulatePackCombobox : {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            cmbPackCode.SelectedIndex = 0; // Select the first item by default
        }

        // 1. Blacklist uses friendly names cleanly
        public static HashSet<string> SessionBlacklist = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            //"Yuri_G","master","Jessica"
        };

        public string SelectTheCredentialsByLoggedUser(AppSettings settings)
        {
            string currentUser = WindowsIdentity.GetCurrent().Name.Split('\\').LastOrDefault() ?? string.Empty;

            //if (currentUser.Equals("lgt", StringComparison.OrdinalIgnoreCase))
            //{
            //    this.AppendLog($"Blacklisted users: {string.Join(", ", SessionBlacklist)}\n", Color.Red);
            //}

            // 2. Define tokens cleanly in one single place
            string Yulia = "6D3162B8E0F34660BCF256E7BBC3524C";
            string Yuri_G = "6ADFFD01B1B04B10A4F8FD7BCA8631D8";
            string master = "AEF3B8E8189A481786598CCCFD16A56A";
            string Jessica = "7D4B614B3FD645F584C8661B813B5E98";
            string Daniel = "B59C4AB83FBB4784A3EBA712AF023DE9";

            // 3. Simple local mapping function to translate the GUID back to a string name
            string GetNameFromToken(string token) => token switch
            {
                _ when token == Yulia => nameof(Yulia),
                _ when token == Yuri_G => nameof(Yuri_G),
                _ when token == master => nameof(master),
                _ when token == Jessica => nameof(Jessica),
                _ when token == Daniel => nameof(Daniel),
                _ => string.Empty
            };

            List<string> apiPriority = currentUser switch
            {
                "lgt01" => new() { Yulia, Yuri_G, master, Jessica, Daniel },
                "rbtwh" => new() { Jessica, Yuri_G, master, Yulia, Daniel },
                "rbtwh2" => new() { Yuri_G, Jessica, master, Yulia, Daniel },
                _ => new() { master, Jessica, Yuri_G, Yulia, Daniel }
            };

            // 4. Resolve the name before checking the blacklist
            string chosenApi = apiPriority.FirstOrDefault(token => !SessionBlacklist.Contains(GetNameFromToken(token)))
                            ?? apiPriority.FirstOrDefault();

            if (string.IsNullOrEmpty(chosenApi))
            {
                throw new InvalidOperationException("No API credentials available.");
            }

            return GetCredsByName(chosenApi, settings);
        }

        // 5. Cleaned up helper utilizing the actual local variables concept via switch mapping
        private string GetCredsByName(string apiToken, AppSettings settings)
        {
            // Use clear pattern matching instead of duplicating magic strings
            var (user, pass) = apiToken switch
            {
                "6D3162B8E0F34660BCF256E7BBC3524C" => (settings.Api2Username, settings.Api2Password), // Yulia
                "6ADFFD01B1B04B10A4F8FD7BCA8631D8" => (settings.Api3Username, settings.Api3Password), // Yuri_G
                "AEF3B8E8189A481786598CCCFD16A56A" => (settings.Api4Username, settings.Api4Password), // master
                "7D4B614B3FD645F584C8661B813B5E98" => (settings.Api5Username, settings.Api5Password), // Jessica
                _ => (settings.ApiUsername, settings.ApiPassword)   // Daniel / Default
            };

            return Convert.ToBase64String(Encoding.ASCII.GetBytes($"{user}:{pass}"));
        }

        public string GetApiName(string credentials, AppSettings settings)
        {
            try
            {
                // This decodes the "Basic [base64]" string you just sent
                string decoded = Encoding.ASCII.GetString(Convert.FromBase64String(credentials));
                // Returns the token part (everything before the colon)
                return decoded.Split(':')[0];
            }
            catch
            {
                return "unknown";
            }
        }

        public class WarehouseService
        {

            public static async Task InsertDocumentAsync(Document document, FrmPriorityAPI formInstance, AppSettings settings)
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // Try up to 2 times (Initial attempt + 1 failover)
                    for (int attempt = 1; attempt <= 5; attempt++)
                    {
                        try
                        {
                            string credentials = formInstance.SelectTheCredentialsByLoggedUser(settings);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                            string apiUrl = $"{baseUrl}/DOCUMENTS_P";
                            string jsonPayload = JsonConvert.SerializeObject(document);
                            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                            //MessageBox.Show(jsonPayload, "Raw JSON Payload");

                            HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                            if (response.IsSuccessStatusCode)
                            {
                                string responseBody = await response.Content.ReadAsStringAsync();
                                var responseJson = JObject.Parse(responseBody);
                                string docNo = responseJson["DOCNO"]?.ToString();
                                string insertedIpn = formInstance.txtbInputIPN.Text;

                                // UI Updates must be on UI Thread
                                formInstance.Invoke((System.Windows.Forms.MethodInvoker)delegate
                                {
                                    formInstance.comboBox1_SelectedIndexChanged(formInstance.cmbWarehouseList, EventArgs.Empty);
                                    formInstance.txtbInputIPN.Clear();
                                    formInstance.txtbInputMFPN.Clear();
                                    formInstance.txtbPartDescription.Clear();
                                    formInstance.txtbManufacturer.Clear();
                                    formInstance.txtbInputQty.Clear();
                                    formInstance.txtbPART.Clear();
                                    formInstance.AppendLog($"{insertedIpn} inserted. Doc: {docNo}\n", Color.Green);
                                });
                                return; // Exit successfully
                            }
                            else
                            {
                                string errorContent = await response.Content.ReadAsStringAsync();

                                // Check for Quota Exhausted (403 or 429)
                                if ((response.StatusCode == System.Net.HttpStatusCode.Forbidden && attempt == 1))
                                {
                                    string failedApi = formInstance.GetApiName(credentials, settings);
                                    FrmPriorityAPI.SessionBlacklist.Add(failedApi);

                                    formInstance.AppendLog($"Quota hit for {failedApi}. Blacklisting and retrying...\n", Color.Orange);
                                    continue; // Jump to next iteration of 'for' loop
                                }

                                // Permanent Error
                                Clipboard.SetText($"Error: {response.StatusCode}\n{errorContent}");
                                formInstance.AppendLog($"Error: {response.StatusCode}\n{errorContent}\n", Color.Red);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            formInstance.AppendLog($"Error in InsertDocumentAsync: {ex.Message}\n", Color.Red);
                            return;
                        }
                    }
                }
            }


            public static async Task TransfertDocumentAsync(TDocument document, FrmPriorityAPI formInstance, AppSettings settings)
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        string credentials = formInstance.SelectTheCredentialsByLoggedUser(settings);

                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                        // Construct the API URL
                        string apiUrl = $"{baseUrl}/DOCUMENTS_T";
                        // Serialize the document to JSON
                        string jsonPayload = JsonConvert.SerializeObject(document);
                        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                        // Make the HTTP POST request
                        HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                        // Check if the response indicates success
                        if (response.IsSuccessStatusCode)
                        {
                            // Read the response content
                            string responseBody = await response.Content.ReadAsStringAsync();
                            var responseJson = JObject.Parse(responseBody);
                            // MessageBox.Show(responseJson.ToString());
                            string docNo = responseJson["DOCNO"]?.ToString();
                            //MessageBox.Show(docNo);
                            string insertedIpn = formInstance.txtbInputIPN.Text;
                            formInstance.comboBox1_SelectedIndexChanged(formInstance.cmbWarehouseList, EventArgs.Empty);

                            formInstance.AppendLog($"{insertedIpn} successfully transferred. Document number: {docNo}\n", Color.Green);

                            formInstance.txtbInputIPN.Clear();
                            formInstance.txtbInputMFPN.Clear();
                            formInstance.txtbPartDescription.Clear();
                            formInstance.txtbManufacturer.Clear();
                            formInstance.txtbInputQty.Clear();
                            formInstance.txtbPART.Clear();

                        }
                        else
                        {
                            // Read the error content
                            string errorContent = await response.Content.ReadAsStringAsync();
                            Clipboard.SetText($"Error: {response.StatusCode}\n{errorContent}");
                            //MessageBox.Show($"Error: {response.StatusCode}\n{errorContent}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            formInstance.AppendLog($"Error: {response.StatusCode}\n{errorContent}\n");
                            formInstance.txtLog.ScrollToCaret();
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        //MessageBox.Show($"Request error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        formInstance.AppendLog($"Request error TransfertDocumentAsync: {ex.Message}\n");
                        formInstance.txtLog.ScrollToCaret();
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        formInstance.AppendLog($"An error occurred TransfertDocumentAsync: {ex.Message}\n");
                        formInstance.txtLog.ScrollToCaret();
                    }
                }
            }
            public static async Task UpdateDocumentStatusAsync(string docNo, string statDes, string flag, FrmPriorityAPI formInstance, AppSettings settings)
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.Api3Username}:{settings.Api3Password}"));
                        string credentials = formInstance.SelectTheCredentialsByLoggedUser(settings);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                        // Construct the API URL
                        string apiUrl = $"{baseUrl}/DOCUMENTS_P('{docNo}')";
                        // Create the update payload
                        var updatePayload = new
                        {
                            STATDES = statDes,
                            FLAG = flag
                        };
                        // Serialize the update payload to JSON
                        string jsonPayload = JsonConvert.SerializeObject(updatePayload);
                        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                        // Make the HTTP PATCH request
                        HttpResponseMessage response = await client.PatchAsync(apiUrl, content);
                        // Check if the response indicates success
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Document status successfully updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Read the error content
                            string errorContent = await response.Content.ReadAsStringAsync();
                            Clipboard.SetText($"Error: {response.StatusCode}\n{errorContent}");
                            MessageBox.Show($"Error: {response.StatusCode}\n{errorContent}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        MessageBox.Show($"Request error UpdateDocumentStatusAsync: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred UpdateDocumentStatusAsync: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void SetDarkModeColors(Control parentControl)
        {
            Color backgroundColor = Color.FromArgb(55, 55, 55); // Dark background color
            Color foregroundColor = Color.FromArgb(220, 220, 220); // Light foreground color
            Color borderColor = Color.FromArgb(45, 45, 48); // Border color for controls
            foreach (Control control in parentControl.Controls)
            {
                // Set the background and foreground colors
                control.BackColor = backgroundColor;
                control.ForeColor = foregroundColor;
                // Handle specific control types separately
                if (control is Button button)
                {
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = borderColor;
                    button.ForeColor = foregroundColor;
                }
                else if (control is System.Windows.Forms.GroupBox groupBox)
                {
                    groupBox.ForeColor = foregroundColor;
                }
                else if (control is TextBox textBox)
                {
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.BackColor = backgroundColor;
                    textBox.ForeColor = foregroundColor;
                }
                else if (control is System.Windows.Forms.Label label)
                {
                    label.BackColor = backgroundColor;
                    label.ForeColor = foregroundColor;
                }
                else if (control is TabControl tabControl)
                {
                    tabControl.BackColor = backgroundColor;
                    tabControl.ForeColor = foregroundColor;
                    foreach (TabPage tabPage in tabControl.TabPages)
                    {
                        tabPage.BackColor = backgroundColor;
                        tabPage.ForeColor = foregroundColor;
                    }
                }
                else if (control is DataGridView dataGridView)
                {
                    dataGridView.EnableHeadersVisualStyles = false;
                    dataGridView.BackgroundColor = backgroundColor;
                    dataGridView.ColumnHeadersDefaultCellStyle.BackColor = borderColor;
                    dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = foregroundColor;
                    dataGridView.RowHeadersDefaultCellStyle.BackColor = borderColor;
                    dataGridView.DefaultCellStyle.BackColor = backgroundColor;
                    dataGridView.DefaultCellStyle.ForeColor = foregroundColor;
                    dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
                    dataGridView.DefaultCellStyle.SelectionForeColor = foregroundColor;
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        column.HeaderCell.Style.BackColor = borderColor;
                        column.HeaderCell.Style.ForeColor = foregroundColor;
                    }
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.FlatStyle = FlatStyle.Flat;
                    comboBox.BackColor = backgroundColor;
                    comboBox.ForeColor = foregroundColor;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.BackColor = backgroundColor;
                    dateTimePicker.ForeColor = foregroundColor;
                }
                // Recursively update controls within containers
                if (control.Controls.Count > 0)
                {
                    SetDarkModeColors(control);
                }
            }
        }
        private void AttachTextBoxEvents(Control parentControl)
        {
            foreach (Control control in parentControl.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Enter += TextBox_Enter;
                    textBox.Leave += TextBox_Leave;
                }
                // Recursively attach events to controls within containers
                if (control.Controls.Count > 0)
                {
                    AttachTextBoxEvents(control);
                }
            }
        }
        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.LightGreen;
                textBox.ForeColor = Color.Black;
            }
        }
        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.FromArgb(30, 30, 30); // Dark background color
                textBox.ForeColor = Color.FromArgb(220, 220, 220); // Light foreground color
            }
        }
        private async void txtbInputIPN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lastUserInput = (TextBox)sender; // Store the last input TextBox
                string partName = txtbInputIPN.Text;
                string url = $"{baseUrl}/PARTMNFONE?$filter=PARTNAME eq '{partName}'&$select=MNFPARTNAME,PARTDES,MNFNAME,PART";
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers if needed
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        // Set the Authorization header
                        //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                        //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.Api3Username} : {settings.Api3Password}"));
                        string credentials = SelectTheCredentialsByLoggedUser(settings);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                        // Make the HTTP GET request
                        HttpResponseMessage response = await client.GetAsync(url);
                        response.EnsureSuccessStatusCode();
                        // Read the response content
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Parse the JSON response
                        ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(responseBody);
                        // Check if the response contains any data
                        if (apiResponse.value != null && apiResponse.value.Count > 0)
                        {
                            PR_PART part = apiResponse.value[0];
                            // Populate the textboxes with the data
                            txtbInputMFPN.Text = part.MNFPARTNAME;
                            txtbPartDescription.Text = part.PARTDES;
                            txtbManufacturer.Text = part.MNFNAME;
                            txtbPART.Text = part.PART.ToString();
                            txtbInputQty.Focus();
                            if (chkBSearchKits.Checked)
                            {
                                string thepart = txtbInputIPN.Text.Trim();
                                if (!string.IsNullOrWhiteSpace(thepart))
                                {
                                    await DisplayWorkOrdersByPart(thepart, client);
                                }
                            }
                        }
                        else
                        {
                            txtbInputIPN.Clear();
                            txtbInputIPN.Focus();
                            //MessageBox.Show("No data found for the specified part name.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AutoClosingMessageBox.Show("No data found for the specified part name.", 1000, Color.Red);
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        //MessageBox.Show($"Request error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        AutoClosingMessageBox.Show($"Request error: {ex.Message}", 1000, Color.Red);
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        AutoClosingMessageBox.Show($"Request error: {ex.Message}", 1000, Color.Red);
                    }
                }






            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtbInputIPN.Clear(); txtbInputMFPN.Clear(); txtbPartDescription.Clear(); txtbManufacturer.Clear(); txtbPART.Clear();
            }
        }




        private async Task DisplayWorkOrdersByPart(string partName, HttpClient client)
        {
            flpSerials.Controls.Clear();

            if (string.IsNullOrWhiteSpace(partName))
            {
                AppendLog("❌ Part name is empty!\n", Color.Red);
                return;
            }

            string safePartName = partName.Replace("'", "''"); // Priority OData escape

            try
            {
                // === Stage 1: Get parents ===
                string parentsUrl = $"{baseUrl}/PART?$filter=PARTNAME eq '{safePartName}'" +
                                    "&$select=PARTNAME&$expand=PARTPARENT_SUBFORM($select=PARENTNAME)";

                AppendLog($"Fetching parents for part: {partName}\n", Color.Yellow);

                var parentsResponse = await client.GetStringAsync(parentsUrl);
                var parentsApiResponse = JsonConvert.DeserializeObject<JObject>(parentsResponse);

                var parents = parentsApiResponse["value"]?
                    .SelectMany(p => p["PARTPARENT_SUBFORM"] ?? Enumerable.Empty<JToken>())
                    .Select(x => x["PARENTNAME"]?.ToString())
                    .Where(pn => !string.IsNullOrWhiteSpace(pn))
                    .Distinct()
                    .ToList();

                if (parents == null || parents.Count == 0)
                {
                    AppendLog($"❌ No parents found for part {partName}.\n", Color.Red);
                    return;
                }

                foreach (var parent in parents)
                    AppendLog($"Found parent: {parent}\n", Color.Yellow);

                bool foundAny = false;

                // === Stage 2: For each parent, get work orders ===
                foreach (var parentName in parents)
                {
                    string safeParent = parentName.Replace("'", "''");

                    string serialUrl =
                        $"{baseUrl}/SERIAL?$filter=PARTNAME eq '{safeParent}' " +
                        "and SERIALSTATUSDES ne 'נסגרה' and SERIALSTATUSDES ne 'קיט מלא' " +
                        "&$select=SERIALNAME,SERIALDES,SERIALSTATUSDES" +
                        $"&$expand=TRANSORDER_K_SUBFORM($filter=PARTNAME eq '{safePartName}' and QUANT eq 0;$select=CQUANT)";

                    AppendLog($"Fetching work orders for parent: {parentName}\n", Color.Yellow);

                    var serialResponse = await client.GetStringAsync(serialUrl);
                    var serialApiResponse = JsonConvert.DeserializeObject<JObject>(serialResponse);

                    var serials = serialApiResponse["value"];
                    if (serials == null || !serials.Any())
                        continue;

                    foreach (var serial in serials)
                    {
                        string status = serial["SERIALSTATUSDES"]?.ToString() ?? "";
                        if (status == "נסגרה" || status == "קיט מלא")
                        {
                            AppendLog($"Skipping closed WO {serial["SERIALNAME"]}\n", Color.Gray);
                            continue;
                        }

                        AppendLog($"Found active work order {serial["SERIALNAME"]} for parent {parentName}.\n", Color.Yellow);
                        var kitLines = serial["TRANSORDER_K_SUBFORM"];
                        if (kitLines == null || !kitLines.Any())
                            continue;

                        foundAny = true;

                        string serialName = serial["SERIALNAME"]?.ToString() ?? "(No SerialName)";
                        string serialDesc = serial["SERIALDES"]?.ToString() ?? "(No Description)";

                        // === Build panel UI ===
                        var panel = new Panel
                        {
                            Width = 650,
                            Height = 35,
                            Margin = new Padding(2),
                            BackColor = Color.LightSteelBlue
                        };

                        var btnSerial = new Button
                        {
                            Text = serialName,
                            Width = 120,
                            Height = 30,
                            Tag = serial,
                            Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold),
                            Location = new System.Drawing.Point(0, 2),
                            BackColor = Color.DarkOrange,
                            ForeColor = Color.White
                        };
                        panel.Controls.Add(btnSerial);



                        int currentLeft = btnSerial.Right + 15;

                        foreach (var kit in kitLines)
                        {

                            // Only take the first kit line
                            var firstKit = kitLines.FirstOrDefault();
                            if (firstKit != null)
                            {
                                string cquantRaw = firstKit["CQUANT"]?.ToString() ?? "0";
                                if (int.TryParse(cquantRaw, out int cquant))
                                {
                                    if (cquant < 0)
                                    {
                                        var lblQty = new System.Windows.Forms.Label
                                        {
                                            Text = $"{cquant * (-1)}",
                                            AutoSize = true,
                                            Location = new System.Drawing.Point(currentLeft, 8),
                                            Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold),
                                            ForeColor = Color.White,
                                            BackColor = cquant > 0 ? Color.IndianRed : Color.DarkGreen,
                                            Padding = new Padding(3, 2, 3, 2)
                                        };
                                        panel.Controls.Add(lblQty);
                                    }
                                    else
                                    {
                                        var lblQty = new System.Windows.Forms.Label
                                        {
                                            Text = $"-{cquant}",
                                            AutoSize = true,
                                            Location = new System.Drawing.Point(currentLeft, 8),
                                            Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold),
                                            ForeColor = Color.White,
                                            BackColor = cquant > 0 ? Color.IndianRed : Color.DarkGreen,
                                            Padding = new Padding(3, 2, 3, 2)
                                        };
                                        panel.Controls.Add(lblQty);
                                    }



                                }
                                else
                                {
                                    AppendLog($"⚠ Invalid CQUANT value: '{cquantRaw}'\n", Color.Red);
                                }
                            }

                        }

                        flpSerials.Controls.Add(panel);
                    }
                }

                if (!foundAny)
                {
                    AppendLog($"No active work orders with missing part '{partName}' found.\n", Color.Red);
                }
                else
                {
                    AppendLog("✅ Matching work orders displayed.\n", Color.Green);
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Error in DisplayWorkOrdersByPart: {ex.Message}\nStack Trace: {ex.StackTrace}\n", Color.Red);
            }
        }

        private void printStickerDuplicate(PR_PART wHitem, string originalDateTime)
        {
            try
            {
                string userName = Environment.UserName;
                string fpst = @"C:\\Users\\" + userName + "\\Desktop\\Print_Stickers.xlsx";
                if (userName == "lgt")
                {
                    string message = $"PN:\t{wHitem.PARTNAME}\n" +
                                     $"MFPN:\t{wHitem.MNFPARTNAME}\n" +
                                     $"ItemDesc:\t{wHitem.PARTDES}\n" +
                                     $"QTY:\t{wHitem.QTY}\n" +
                                     $"Updated_on:\t{originalDateTime}";
                    MessageBox.Show(message, "Printed sticker", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (usedMouser)
                    {
                        txtbMouse.Clear();
                        txtbMouse.Focus();
                        usedMouser = false;

                    }
                    else
                    {
                        if (lastUserInput != null)
                        {
                            lastUserInput.Focus();
                        }
                        else
                        {
                            txtbInputIPN.Focus();
                        }
                    }
                }
                else
                {
                    string thesheetName = "Sheet1";
                    string constr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fpst + "; Extended Properties=\"Excel 12.0;HDR=YES;IMEX=0\"";
                    using (OleDbConnection conn = new OleDbConnection(constr))
                    {
                        OleDbCommand cmd = new OleDbCommand();
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "UPDATE [" + thesheetName + "$] SET PN = @PN, MFPN = @MFPN, ItemDesc = @ItemDesc, QTY = @QTY, UPDATEDON = @Updated_on";
                        cmd.Parameters.AddWithValue("@PN", wHitem.PARTNAME);
                        cmd.Parameters.AddWithValue("@MFPN", wHitem.MNFPARTNAME);
                        cmd.Parameters.AddWithValue("@ItemDesc", wHitem.PARTDES);
                        cmd.Parameters.AddWithValue("@QTY", wHitem.QTY);
                        cmd.Parameters.AddWithValue("@Updated_on", originalDateTime);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                    // Switch to English keyboard layout (you can adjust the culture code as needed)
                    InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("en-US"));
                    Microsoft.VisualBasic.Interaction.AppActivate("PN_STICKER_2022.btw - BarTender Designer");
                    SendKeys.SendWait("^p");
                    SendKeys.SendWait("{Enter}");
                    //ComeBackFromPrint();
                    Microsoft.VisualBasic.Interaction.AppActivate("Imperium Tabula Principalis");
                    //txtbInputIPN.Focus();


                    if (usedMouser)
                    {
                        txtbMouse.Clear();
                        txtbMouse.Focus();
                        usedMouser = false;

                    }
                    else
                    {
                        if (lastUserInput != null)
                        {
                            lastUserInput.Focus();
                        }
                        else
                        {
                            txtbInputIPN.Focus();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Sticker printing failed: " + e.Message);
            }
        }


        private void printSticker(PR_PART wHitem)
        {
            try
            {
                string userName = Environment.UserName;
                string fpst = @"C:\\Users\\" + userName + "\\Desktop\\Print_Stickers.xlsx";
                if (userName == "lgt")
                {
                    string message = $"PN:\t{wHitem.PARTNAME}\n" +
                                     $"MFPN:\t{wHitem.MNFPARTNAME}\n" +
                                     $"ItemDesc:\t{wHitem.PARTDES}\n" +
                                     $"QTY:\t{wHitem.QTY}\n" +
                                     $"Updated_on:\t{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";
                    MessageBox.Show(message, "Printed sticker", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (usedMouser)
                    {
                        txtbMouse.Clear();
                        txtbMouse.Focus();
                        usedMouser = false;

                    }
                    else
                    {
                        if (lastUserInput != null)
                        {
                            lastUserInput.Focus();
                        }
                        else
                        {
                            txtbInputIPN.Focus();
                        }
                    }
                }
                else
                {
                    string thesheetName = "Sheet1";
                    string constr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fpst + "; Extended Properties=\"Excel 12.0;HDR=YES;IMEX=0\"";
                    using (OleDbConnection conn = new OleDbConnection(constr))
                    {
                        OleDbCommand cmd = new OleDbCommand();
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "UPDATE [" + thesheetName + "$] SET PN = @PN, MFPN = @MFPN, ItemDesc = @ItemDesc, QTY = @QTY, UPDATEDON = @Updated_on";
                        cmd.Parameters.AddWithValue("@PN", wHitem.PARTNAME);
                        cmd.Parameters.AddWithValue("@MFPN", wHitem.MNFPARTNAME);
                        cmd.Parameters.AddWithValue("@ItemDesc", wHitem.PARTDES);
                        cmd.Parameters.AddWithValue("@QTY", wHitem.QTY);
                        cmd.Parameters.AddWithValue("@Updated_on", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                    // Switch to English keyboard layout (you can adjust the culture code as needed)
                    InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("en-US"));
                    Microsoft.VisualBasic.Interaction.AppActivate("PN_STICKER_2022.btw - BarTender Designer");
                    SendKeys.SendWait("^p");
                    SendKeys.SendWait("{Enter}");
                    //ComeBackFromPrint();
                    Microsoft.VisualBasic.Interaction.AppActivate("Imperium Tabula Principalis");
                    //txtbInputIPN.Focus();


                    if (usedMouser)
                    {
                        txtbMouse.Clear();
                        txtbMouse.Focus();
                        usedMouser = false;

                    }
                    else
                    {
                        if (lastUserInput != null)
                        {
                            lastUserInput.Focus();
                        }
                        else
                        {
                            txtbInputIPN.Focus();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Sticker printing failed: " + e.Message);
            }
        }


        //private void txtbInputQty_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        string ipn = txtbInputIPN.Text.Trim();
        //        string prefix = txtbPrefix.Text.Trim();

        //        // Validate: check only the first 3 characters of IPN
        //        if (ipn.Length < 3 || !ipn.Substring(0, 3).Equals(prefix, StringComparison.OrdinalIgnoreCase))
        //        {
        //            MessageBox.Show($"IPN must start with '{prefix}'.\n Current IPN: '{ipn}' \n Incorrect WAREHOUSE selected !", "Incorrect WAREHOUSE selected !", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //            btnClearFields_Click(sender, e);
        //            cmbWarehouseList.DroppedDown = true;
        //            return;
        //        }

        //        // Call the button1_Click method programmatically
        //        if (chkbNoSticker.Checked)
        //        {
        //            btnMFG_Click(sender, e);
        //        }
        //        else
        //        {
        //            btnMFG_Click(sender, e);
        //            if (!tbtOUT.Checked)
        //            {

        //                btnPrintSticker_Click(sender, e);

        //            }
        //        }
        //    }
        //}

        //private async void txtbInputQty_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        e.SuppressKeyPress = true; // prevents double-scan / ding on Enter

        //        string ipn = txtbInputIPN.Text.Trim();
        //        string prefix = txtbPrefix.Text.Trim();

        //        if (ipn.Length < 3 || !ipn.Substring(0, 3).Equals(prefix, StringComparison.OrdinalIgnoreCase))
        //        {
        //            MessageBox.Show($"IPN must start with '{prefix}'.\n Current IPN: '{ipn}' \n Incorrect WAREHOUSE selected !", "Incorrect WAREHOUSE selected !", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            btnClearFields_Click(sender, e);
        //            cmbWarehouseList.DroppedDown = true;
        //            return;
        //        }

        //        bool inserted = await SubmitMfgAsync();
        //        if (inserted && !chkbNoSticker.Checked && !tbtOUT.Checked)
        //        {
        //            btnPrintSticker_Click(sender, e);
        //        }
        //    }
        //}
        private PR_PART _pendingStickerPart;
        private async void txtbInputQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // prevents double-scan / ding on Enter

                string ipn = txtbInputIPN.Text.Trim();
                string prefix = txtbPrefix.Text.Trim();

                if (ipn.Length < 3 || !ipn.Substring(0, 3).Equals(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"IPN must start with '{prefix}'.\n Current IPN: '{ipn}' \n Incorrect WAREHOUSE selected !", "Incorrect WAREHOUSE selected !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnClearFields_Click(sender, e);
                    cmbWarehouseList.DroppedDown = true;
                    return;
                }

                _pendingStickerPart = null;
                if (!chkbNoSticker.Checked && !tbtOUT.Checked)
                {
                    if (string.IsNullOrEmpty(txtbInputMFPN.Text) ||
                        string.IsNullOrEmpty(txtbPartDescription.Text) ||
                        string.IsNullOrEmpty(txtbManufacturer.Text) ||
                        !int.TryParse(txtbInputQty.Text.Trim(), out int qty) ||
                        qty <= 0)
                    {
                        MessageBox.Show("Please ensure all fields are filled in correctly before printing.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _pendingStickerPart = new PR_PART
                    {
                        PARTNAME = ipn,
                        MNFPARTNAME = txtbInputMFPN.Text.Trim(),
                        PARTDES = txtbPartDescription.Text.Trim(),
                        MNFNAME = txtbManufacturer.Text.Trim(),
                        QTY = qty
                    };
                }

                bool inserted = await SubmitMfgAsync();
                if (inserted && !chkbNoSticker.Checked && !tbtOUT.Checked)
                {
                    btnPrintSticker_Click(sender, e);
                }
                else
                {
                    _pendingStickerPart = null;
                }
            }
        }


        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and control keys (like backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            //
        }
        //private void btnPrintSticker_Click(object sender, EventArgs e)
        //{
        //    // Validate the required fields
        //    if (string.IsNullOrEmpty(txtbInputMFPN.Text) ||
        //        string.IsNullOrEmpty(txtbPartDescription.Text) ||
        //        string.IsNullOrEmpty(txtbManufacturer.Text) ||
        //        string.IsNullOrEmpty(txtbInputQty.Text) ||
        //        !int.TryParse(txtbInputQty.Text, out int qty) ||
        //        qty <= 0)
        //    {
        //        MessageBox.Show("Please ensure all fields are filled in correctly before printing.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }
        //    // Create a PR_PART object with the data from the textboxes
        //    PR_PART part = new PR_PART
        //    {
        //        PARTNAME = txtbInputIPN.Text,
        //        MNFPARTNAME = txtbInputMFPN.Text,
        //        PARTDES = txtbPartDescription.Text,
        //        MNFNAME = txtbManufacturer.Text,
        //        QTY = qty // Set the QTY from textBox5
        //    };
        //    // Call the printSticker method
        //    if (canPrint)
        //    {

        //        printSticker(part);
        //        flpSerials.Controls.Clear();
        //    }

        //}

        private void btnPrintSticker_Click(object sender, EventArgs e)
        {
            PR_PART part = _pendingStickerPart;

            if (part == null)
            {
                if (string.IsNullOrEmpty(txtbInputMFPN.Text) ||
                    string.IsNullOrEmpty(txtbPartDescription.Text) ||
                    string.IsNullOrEmpty(txtbManufacturer.Text) ||
                    string.IsNullOrEmpty(txtbInputQty.Text) ||
                    !int.TryParse(txtbInputQty.Text, out int qty) ||
                    qty <= 0)
                {
                    MessageBox.Show("Please ensure all fields are filled in correctly before printing.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                part = new PR_PART
                {
                    PARTNAME = txtbInputIPN.Text,
                    MNFPARTNAME = txtbInputMFPN.Text,
                    PARTDES = txtbPartDescription.Text,
                    MNFNAME = txtbManufacturer.Text,
                    QTY = qty
                };
            }

            if (canPrint)
            {
                printSticker(part);
                flpSerials.Controls.Clear();
            }

            _pendingStickerPart = null;
        }
        private async void txtbInputMFPN_KeyDown(object sender, KeyEventArgs e, TextBox lastInput)
        {

            if (e.KeyCode == Keys.Enter)
            {
                lastUserInput = lastInput;
                string mnfPartName = txtbInputMFPN.Text;
                string encodedMnfPartName = Uri.EscapeDataString(mnfPartName); // URL-encode the MNFPARTNAME
                string url = $"{baseUrl}/PARTMNFONE?$filter=MNFPARTNAME eq '{encodedMnfPartName}'&$select=PARTNAME,PARTDES,MNFNAME";
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers if needed
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        // Set the Authorization header
                        //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.Api3Username}:{settings.Api3Password}"));
                        string credentials = SelectTheCredentialsByLoggedUser(settings);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                        // Make the HTTP GET request
                        HttpResponseMessage response = await client.GetAsync(url);
                        response.EnsureSuccessStatusCode();
                        // Read the response content
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Parse the JSON response
                        ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(responseBody);
                        // Check if the response contains any data
                        if (apiResponse.value != null && apiResponse.value.Count > 0)
                        {
                            // Filter the response to get the IPN that starts with "SGE"
                            var part = apiResponse.value.FirstOrDefault(p => p.PARTNAME.StartsWith(txtbPrefix.Text));
                            if (part != null)
                            {
                                // Populate the textboxes with the data
                                txtbInputIPN.Text = part.PARTNAME;
                                txtbPartDescription.Text = part.PARTDES;
                                txtbManufacturer.Text = part.MNFNAME;
                                txtbInputQty.Focus();
                                if (chkBSearchKits.Checked)
                                {
                                    string thepart = txtbInputIPN.Text.Trim();
                                    if (!string.IsNullOrWhiteSpace(thepart))
                                    {
                                        await DisplayWorkOrdersByPart(thepart, client);
                                    }
                                }




                                bool flowControl = await GetTheOpenPOforTheIPN();   // Flow control based on PO status
                                if (!flowControl)
                                {
                                    return;
                                }
                                else
                                {

                                    txtbInputQty.Focus();
                                }

                            }
                            else
                            {
                                MessageBox.Show($"No IPN found that starts with {txtbPrefix.Text}.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("No data found for the specified manufacturer part name.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        MessageBox.Show($"Request error txtbInputMFPN_KeyDown: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred txtbInputMFPN_KeyDown: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void btnClearFields_Click(object sender, EventArgs e)
        {
            txtbInputIPN.Clear();
            txtbInputMFPN.Clear();
            txtbPartDescription.Clear();
            txtbManufacturer.Clear();
            txtbPART.Clear();
            txtbMouse.Clear();
            txtbUberAvlDecoder.Clear();
        }
        List<Warehouse> loadedWareHouses = new List<Warehouse>();
        private async void button3_Click(object sender, EventArgs e)
        {
            await LoadWarehouseData();
        }
        private async Task LoadWarehouseData()
        {
            AppendLog($"Loading warehouses list...\n");
            string url = $"{baseUrl}/WAREHOUSES?$select=WARHSNAME,WARHSDES,WARHS";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Set the request headers if needed
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    // Set the Authorization header

                    //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.ApiUsername}:{settings.ApiPassword}"));
                    string credentials = SelectTheCredentialsByLoggedUser(settings);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                    // Make the HTTP GET request
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    // Parse the JSON response
                    WarehouseApiResponse apiResponse = JsonConvert.DeserializeObject<WarehouseApiResponse>(responseBody);
                    // Check if the response contains any data
                    if (apiResponse.value != null && apiResponse.value.Count > 0)
                    {
                        // Populate the combobox with the data
                        cmbWarehouseList.Items.Clear();
                        loadedWareHouses.Clear(); // Clear the list before adding new items
                        foreach (var warehouse in apiResponse.value)
                        {
                            cmbWarehouseList.Items.Add($"{warehouse.WARHSNAME} - {warehouse.WARHSDES}");
                            loadedWareHouses.Add(warehouse);
                        }
                        // Set the autocomplete source
                        cmbWarehouseList.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        cmbWarehouseList.AutoCompleteSource = AutoCompleteSource.ListItems;
                    }
                    else
                    {
                        MessageBox.Show("No data found for the warehouses.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Request error LoadWarehouseData: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred LoadWarehouseData: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            cmbWarehouseList.DroppedDown = true; // Open the dropdown list
        }


        private Dictionary<string, string> avlDictionary = new Dictionary<string, string>();






        //private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (cmbWarehouseList.SelectedItem == null) return;

        //    string selectedWarehouse = cmbWarehouseList.SelectedItem.ToString().Split(' ')[0];
        //    string selectedWarehouseDesc = cmbWarehouseList.SelectedItem.ToString().Substring(selectedWarehouse.Length).Trim();

        //    AppendLog($"Loading {selectedWarehouse} stock data...\n");

        //    try
        //    {
        //        // -------------------------------------------------------------
        //        // STEP 1: Fetch Balances (WARHSBAL)
        //        // -------------------------------------------------------------
        //        string balanceUrl = $"{baseUrl}/WAREHOUSES?$filter=WARHSNAME eq '{Uri.EscapeDataString(selectedWarehouse)}'" +
        //                            $"&$select=WARHSNAME" +
        //                            $"&$expand=WARHSBAL_SUBFORM($filter=PARTNAME eq '{selectedWarehouse}*';" +
        //                            $"$select=PARTNAME,PARTDES,BALANCE,CDATE,PART)";

        //        using var balanceRequest = new HttpRequestMessage(HttpMethod.Get, balanceUrl);
        //        balanceRequest.Headers.Accept.Clear();
        //        balanceRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //        string usedUser = ApiHelper.AuthenticateClient(balanceRequest);
        //        //RegisterTransaction(usedUser);

        //        using var balanceResponse = await _sharedHttpClient.SendAsync(balanceRequest, HttpCompletionOption.ResponseHeadersRead);
        //        balanceResponse.EnsureSuccessStatusCode();

        //        string balanceResponseBody = await balanceResponse.Content.ReadAsStringAsync();
        //        var balanceApiResponse = JsonConvert.DeserializeObject<WarehouseApiResponse>(balanceResponseBody);

        //        var warehouseBalances = balanceApiResponse?.value?
        //            .Where(w => w.WARHSBAL_SUBFORM != null)
        //            .SelectMany(w => w.WARHSBAL_SUBFORM)
        //            .ToList();

        //        if (warehouseBalances == null || !warehouseBalances.Any())
        //        {
        //            dataTable.Rows.Clear();
        //            MessageBox.Show("Selected warehouse has no active stock balances.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            return;
        //        }

        //        // Consolidate split rows caused by work orders / serialization
        //        var consolidatedBalances = warehouseBalances
        //            .GroupBy(b => b.PARTNAME ?? string.Empty)
        //            .Select(g => new
        //            {
        //                PartName = g.Key,
        //                FirstItem = g.First(),
        //                TotalBalance = g.Sum(b => b.BALANCE)
        //            })
        //            .ToList();

        //        // -------------------------------------------------------------
        //        // STEP 2: Instant DataGrid Population (No API calls for MFPN yet)
        //        // -------------------------------------------------------------
        //        dataTable.Rows.Clear();

        //        foreach (var entry in consolidatedBalances)
        //        {
        //            try
        //            {
        //                string partName = entry.PartName;
        //                string partDes = entry.FirstItem.PARTDES ?? string.Empty;
        //                int balanceValue = entry.TotalBalance;
        //                string cDate = entry.FirstItem.CDATE?.Length >= 10 ? entry.FirstItem.CDATE.Substring(0, 10) : (entry.FirstItem.CDATE ?? string.Empty);
        //                int partId = entry.FirstItem.PART;

        //                // Insert with empty MFPN; viewport loader will populate visible rows
        //                dataTable.Rows.Add(partName, string.Empty, partDes, balanceValue, cDate, partId);
        //            }
        //            catch (Exception ex)
        //            {
        //                AppendLog($"Error adding row: {ex.Message}\n");
        //            }
        //        }

        //        groupBox3.Text = $"Warehouse  {selectedWarehouse} {selectedWarehouseDesc}";
        //        ColorTheRows(dataGridView1);

        //        if (lastUserInput != null)
        //        {
        //            lastUserInput.Focus();
        //        }
        //        else
        //        {
        //            txtbInputIPN.Focus();
        //        }

        //        txtbPrefix.Text = selectedWarehouse;

        //        // -------------------------------------------------------------
        //        // STEP 3: Fetch MFPN ONLY for the currently displayed screen rows
        //        // -------------------------------------------------------------
        //        await FetchMfpnForVisibleRowsAsync();

        //        AppendLog($"Done\n");
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendLog($"An error occurred in comboBox1_SelectedIndexChanged: {ex.Message}\n");
        //    }
        //}



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbWarehouseList.SelectedItem == null) return;

            string raw = cmbWarehouseList.SelectedItem.ToString();
            string selectedWarehouse = raw.Split(' ')[0];
            string selectedWarehouseDesc = raw.Length > selectedWarehouse.Length
                ? raw.Substring(selectedWarehouse.Length).Trim()
                : string.Empty;

            // Set UI Context without firing any API calls
            groupBox3.Text = $"Warehouse: {selectedWarehouse} {selectedWarehouseDesc}";
            txtbPrefix.Text = selectedWarehouse;

            // Reset grid to clean state ready for receiving
            dataTable.Rows.Clear();

            AppendLog($"Active warehouse switched to {selectedWarehouse}. Ready for part scan/entry.\n");

            // Immediately focus scanner/keyboard entry
            txtbInputIPN.Clear();
            txtbInputIPN.Focus();
        }







        void AppendLog(string message, Color? color = null)
        {
            // Ensure message ends with a newline
            if (!message.EndsWith("\n"))
                message += "\n";

            if (color == null)
            {
                txtLog.AppendText(message);
            }
            else
            {
                int start = txtLog.TextLength;
                txtLog.AppendText(message);
                int end = txtLog.TextLength;

                txtLog.Select(start, end - start);
                txtLog.SelectionColor = color.Value;
                txtLog.SelectionLength = 0; // reset selection
            }

            txtLog.ScrollToCaret();
        }



        private async Task ExtractMFPNForRow(DataGridViewRow row)
        {
            var partId = (int)row.Cells["PART"].Value;
            var partName = row.Cells["PARTNAME"].Value.ToString();
            string partUrl = $"{baseUrl}/PARTMNFONE?$filter=PART eq {partId}&$select=MNFPARTNAME";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Set the request headers if needed
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    // Set the Authorization header
                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");

                    // Make the HTTP GET request for part details
                    HttpResponseMessage partResponse = await client.GetAsync(partUrl);
                    partResponse.EnsureSuccessStatusCode();
                    // Read the response content
                    string partResponseBody = await partResponse.Content.ReadAsStringAsync();
                    // Parse the JSON response
                    var partApiResponse = JsonConvert.DeserializeObject<ApiResponse>(partResponseBody);
                    // Check if the response contains any data
                    if (partApiResponse.value != null && partApiResponse.value.Count > 0)
                    {
                        var part = partApiResponse.value[0];
                        // Directly update the DataGridView cell
                        row.Cells["MNFPARTNAME"].Value = part.MNFPARTNAME;
                        dataGridView1.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("No data found for the selected part.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Request error ExtractMFPNForRow: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred ExtractMFPNForRow: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            await Task.Delay(100); // Delay for 1 second
        }

        //UPDATED 202609070851

        // --- 1. Static Client Pool(Prevents socket exhaustion and thread-safety issues) ---
        private static readonly ConcurrentBag<HttpClient> _clientPool = new();
        private static readonly object _poolInitLock = new();
        private static bool _poolInitialized = false;

        private void EnsureClientPool()
        {
            if (_poolInitialized) return;
            lock (_poolInitLock)
            {
                if (_poolInitialized) return;

                // Directly access the static Count property on the static ApiUserPool class
                int poolSize = Math.Max(1, ApiUserPool.Count);

                for (int i = 0; i < poolSize; i++)
                {
                    var handler = new SocketsHttpHandler
                    {
                        PooledConnectionLifetime = TimeSpan.FromMinutes(15),
                        MaxConnectionsPerServer = 10
                    };
                    var client = new HttpClient(handler);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // Pre-authenticate each persistent client with a dedicated round-robin identity
                    ApiHelper.AuthenticateClient(client);

                    _clientPool.Add(client);
                }
                _poolInitialized = true;
            }
        }

        private async Task<T> ExecuteWithPooledClientAsync<T>(Func<HttpClient, Task<T>> action)
        {
            EnsureClientPool();
            if (!_clientPool.TryTake(out var client))
            {
                var handler = new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(15) };
                client = new HttpClient(handler);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                ApiHelper.AuthenticateClient(client);
            }

            try
            {
                return await action(client);
            }
            finally
            {
                _clientPool.Add(client);
            }
        }

        // --- 2. Main Event Handler ---
        private async void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // --- 3. Batched Document Enrichment ---
        private async Task EnrichGridBatchedAsync(string partName, List<string> docNumbers)
        {
            // Group document IDs by target endpoint to minimize API roundtrips
            var groupedDocs = docNumbers
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .GroupBy(GetDocTypeEndpoint)
                .ToList();

            var enrichmentData = new ConcurrentDictionary<string, (string UDate, string BookNum, string PackCode)>(StringComparer.OrdinalIgnoreCase);

            // Fetch each document group concurrently using pooled clients
            var fetchTasks = groupedDocs.Select(async group =>
            {
                var config = group.Key;
                var docs = group.ToList();

                // Prevent query URLs from exceeding length limits by chunking to 25 items per request
                const int maxChunkSize = 40;
                for (int i = 0; i < docs.Count; i += maxChunkSize)
                {
                    var chunk = docs.Skip(i).Take(maxChunkSize).ToList();
                    await FetchDocumentChunkAsync(config, chunk, partName, enrichmentData);
                }
            });

            await Task.WhenAll(fetchTasks);

            // Update UI strictly on the main thread in a single fast pass
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                var docNo = row.Cells["LOGDOCNO"].Value?.ToString();
                if (docNo != null && enrichmentData.TryGetValue(docNo, out var data))
                {
                    row.Cells["UDATE"].Value = data.UDate;
                    row.Cells["BOOKNUM"].Value = data.BookNum;
                    row.Cells["PACKNAME"].Value = data.PackCode;
                }
            }

            if (dataGridView2.Columns.Contains("UDATE"))
            {
                dataGridView2.Sort(dataGridView2.Columns["UDATE"], ListSortDirection.Descending);
            }
        }

        // --- 4. Chunk Fetch Worker with Retry Policy ---
        private async Task FetchDocumentChunkAsync(
            DocEndpointConfig config,
            List<string> docChunk,
            string partName,
            ConcurrentDictionary<string, (string UDate, string BookNum, string PackCode)> results)
        {
            string filterExpr = string.Join(" or ", docChunk.Select(d => $"{config.KeyField} eq '{Uri.EscapeDataString(d)}'"));

            // Subform filter isolates only the target part directly on the server
            string expandClause = !string.IsNullOrEmpty(config.SubformName)
                ? $"&$expand={config.SubformName}($filter=PARTNAME eq '{Uri.EscapeDataString(partName)}';$select=PARTNAME,PACKCODE{(config.EntitySet == "SERIAL" ? ",CURDATE" : "")})"
                : "";

            string selectClause = $"&$select={config.KeyField},{(config.EntitySet == "AFORM" ? "CURDATE" : "UDATE")}{(config.HasBookNum ? ",BOOKNUM" : "")}";
            string url = $"{baseUrl}/{config.EntitySet}?$filter=({filterExpr}){expandClause}{selectClause}";

            const int maxRetries = 3;
            for (int retry = 0; retry <= maxRetries; retry++)
            {
                try
                {
                    string body = await ExecuteWithPooledClientAsync(async client =>
                    {
                        using var response = await client.GetAsync(url);
                        if (response.StatusCode == (System.Net.HttpStatusCode)429)
                        {
                            throw new HttpRequestException("429", null, System.Net.HttpStatusCode.TooManyRequests);
                        }
                        response.EnsureSuccessStatusCode();
                        return await response.Content.ReadAsStringAsync();
                    });

                    var json = JObject.Parse(body);
                    if (json["value"] is not JArray items) return;

                    foreach (var doc in items)
                    {
                        string docNo = doc[config.KeyField]?.ToString();
                        if (string.IsNullOrEmpty(docNo)) continue;

                        string uDate = config.EntitySet == "AFORM"
                            ? doc["CURDATE"]?.ToString()
                            : doc["UDATE"]?.ToString();

                        string bookNum = config.HasBookNum ? doc["BOOKNUM"]?.ToString() : null;
                        string packCode = null;

                        if (!string.IsNullOrEmpty(config.SubformName) && doc[config.SubformName] is JArray lines)
                        {
                            var matchingLine = lines.FirstOrDefault(l => l["PARTNAME"]?.ToString() == partName);
                            if (matchingLine != null)
                            {
                                packCode = matchingLine["PACKCODE"]?.ToString();

                                if (config.EntitySet == "SERIAL")
                                {
                                    var curDateStr = matchingLine["CURDATE"]?.ToString();
                                    if (DateTime.TryParse(curDateStr, out DateTime curDate))
                                    {
                                        uDate = curDate.Date.AddDays(1).AddSeconds(-1).ToString();
                                    }
                                    else
                                    {
                                        uDate = curDateStr;
                                    }
                                }
                            }
                        }

                        results[docNo] = (uDate, bookNum, packCode);
                    }

                    return; // Succeeded, exit retry loop
                }
                catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    if (retry == maxRetries)
                    {
                        AppendLog($"Exhausted 429 retries for chunk starting with {docChunk.First()}\n", Color.Red);
                        return;
                    }
                    int delayMs = 500 * (int)Math.Pow(2, retry);
                    AppendLog($"429 rate limit hit. Backing off {delayMs}ms (Attempt {retry + 1})...\n", Color.Orange);
                    await Task.Delay(delayMs);
                }
                catch (Exception ex)
                {
                    AppendLog($"Batch fetch failed for {config.EntitySet}: {ex.Message}\n", Color.Red);
                    return;
                }
            }
        }

        // --- 5. Supporting Endpoint Record & Grid Setup ---
        private record DocEndpointConfig(string EntitySet, string KeyField, string SubformName, bool HasBookNum, bool HasTopLevelDate);

        private DocEndpointConfig GetDocTypeEndpoint(string docNo)
        {
            return docNo switch
            {
                var s when s.StartsWith("GR", StringComparison.OrdinalIgnoreCase) =>
                    new DocEndpointConfig("DOCUMENTS_P", "DOCNO", "TRANSORDER_P_SUBFORM", true, true),
                var s when s.StartsWith("WR", StringComparison.OrdinalIgnoreCase) =>
                    new DocEndpointConfig("DOCUMENTS_T", "DOCNO", "TRANSORDER_T_SUBFORM", true, true),
                var s when s.StartsWith("ROB", StringComparison.OrdinalIgnoreCase) =>

                    new DocEndpointConfig("SERIAL", "SERIALNAME", "TRANSORDER_K_SUBFORM", false, false),
                var s when s.StartsWith("SH", StringComparison.OrdinalIgnoreCase) =>
                    new DocEndpointConfig("DOCUMENTS_D", "DOCNO", "TRANSORDER_D_SUBFORM", true, true),
                var s when s.StartsWith("IC", StringComparison.OrdinalIgnoreCase) =>
                    new DocEndpointConfig("DOCUMENTS_C", "DOCNO", null, true, true),
                var s when s.StartsWith("RD", StringComparison.OrdinalIgnoreCase) =>
                    new DocEndpointConfig("AFORM", "FORMNAME", null, false, true),
                _ =>
                    new DocEndpointConfig("DOCUMENTS_P", "DOCNO", "TRANSORDER_P_SUBFORM", true, true)
            };
        }

        private void InitializeMovementsGrid()
        {
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Columns.Clear();
            dataGridView2.Columns.AddRange(new DataGridViewColumn[]
            {
        new DataGridViewTextBoxColumn { DataPropertyName = "UDATE", HeaderText = "Transaction Date", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "UDATE" },
        new DataGridViewTextBoxColumn { DataPropertyName = "LOGDOCNO", HeaderText = "Document Number", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "LOGDOCNO" },
        new DataGridViewTextBoxColumn { DataPropertyName = "DOCDES", HeaderText = "DOCDES", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "DOCDES" },
        new DataGridViewTextBoxColumn { DataPropertyName = "SUPCUSTNAME", HeaderText = "Source_Requester", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "SUPCUSTNAME" },
        new DataGridViewTextBoxColumn { DataPropertyName = "BOOKNUM", HeaderText = "Client`s Document", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "BOOKNUM" },
        new DataGridViewTextBoxColumn { DataPropertyName = "TQUANT", HeaderText = "QTY", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "TQUANT" },
        new DataGridViewTextBoxColumn { DataPropertyName = "PACKNAME", HeaderText = "PACK", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, Name = "PACKNAME" }
            });
            dataGridView2.Rows.Clear();
        }


        //UPDATED 202609070851








        public async Task<List<(string PackCode, string BookNum, string Date)>> FetchPackCodeAsync(string logDocNo, string partName, int quant)
        {
            List<(string PackCode, string BookNum, string Date)> results = new List<(string PackCode, string BookNum, string Date)>();
            string url;
            if (logDocNo.StartsWith("GR"))
            {
                // Handle GR documents
                url = $"{baseUrl}/DOCUMENTS_P?$filter=DOCNO eq '{logDocNo}'&$expand=TRANSORDER_P_SUBFORM";
            }
            else if (logDocNo.StartsWith("WR"))
            {
                // Handle GR documents
                url = $"{baseUrl}/DOCUMENTS_T?$filter=DOCNO eq '{logDocNo}'&$expand=TRANSORDER_T_SUBFORM";
            }
            else if (logDocNo.StartsWith("SH"))
            {
                // Handle GR documents
                url = $"{baseUrl}/DOCUMENTS_D?$filter=DOCNO eq '{logDocNo}'&$expand=TRANSORDER_D_SUBFORM";
            }
            else if (logDocNo.StartsWith("ROB"))
            {
                url = $"{baseUrl}/SERIAL?$filter=SERIALNAME eq '{logDocNo}'";
            }
            else if (logDocNo.StartsWith("IC"))
            {
                url = $"{baseUrl}/DOCUMENTS_C?$filter=DOCNO eq '{logDocNo}'";
            }
            else if (logDocNo.StartsWith("RD"))
            {
                url = $"{baseUrl}/AFORM?$filter=FORMNAME eq '{logDocNo}'&$select=CURDATE,FORMNAME";
            }
            else
            {
                // Handle other document types if needed
                url = $"{baseUrl}/DOCUMENTS_P?$filter=DOCNO eq '{logDocNo}'&$expand=TRANSORDER_P_SUBFORM";
            }
            results = await FetchPackCodeFromUrlAsync(url, logDocNo, partName, quant, logDocNo.StartsWith("ROB"));
            return results;
        }
        private async Task<List<(string PackCode, string BookNum, string Date)>> FetchPackCodeFromUrlAsync(string url, string logDocNo, string partName, int quant, bool isRobDocument)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Set the request headers if needed
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    // Set the Authorization header



                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");

                    // Make the HTTP GET request
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    // Parse the JSON response
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    if (apiResponse == null || apiResponse["value"] == null || !apiResponse["value"].Any())
                    {
                        return new List<(string PackCode, string BookNum, string Date)>();
                    }
                    var document = apiResponse["value"].FirstOrDefault();
                    if (document == null)
                    {
                        return new List<(string PackCode, string BookNum, string Date)>();
                    }
                    var results = new List<(string PackCode, string BookNum, string Date)>();
                    if (isRobDocument)
                    {
                        // Handle ROB document logic
                        string packCode = document["PACKCODE"]?.ToString();
                        string bookNum = document["BOOKNUM"]?.ToString();
                        string date = document["UDATE"]?.ToString();
                        results.Add((packCode, bookNum, date));
                    }
                    else if (logDocNo.StartsWith("WR"))
                    {
                        // Handle WR document logic
                        var transOrders = document["TRANSORDER_T_SUBFORM"]?.ToList();
                        if (transOrders == null)
                        {
                            return new List<(string PackCode, string BookNum, string Date)>();
                        }
                        // Find all matching PARTNAME and QUANT
                        var matchingOrders = transOrders.Where(t => t["PARTNAME"].ToString() == partName && int.Parse(t["QUANT"].ToString()) == quant).ToList();
                        foreach (var matchingOrder in matchingOrders)
                        {
                            string packCode = matchingOrder["PACKCODE"]?.ToString();
                            string bookNum = document["BOOKNUM"]?.ToString();
                            string date = await FetchUDateAsync(logDocNo);
                            results.Add((packCode, bookNum, date));
                        }
                    }
                    else if (logDocNo.StartsWith("SH"))
                    {
                        // Handle SH document logic
                        string bookNum = document["CDES"]?.ToString();
                        string date = document["UDATE"]?.ToString();
                        results.Add((null, bookNum, date));
                    }
                    else if (logDocNo.StartsWith("IC"))
                    {
                        // Handle SH document logic
                        string bookNum = document["CDES"]?.ToString();
                        string date = document["UDATE"]?.ToString();
                        results.Add((null, bookNum, date));
                    }
                    else if (logDocNo.StartsWith("RD"))
                    {
                        // Handle RD document logic
                        string bookNum = document["FORMNAME"]?.ToString();
                        string date = document["CURDATE"]?.ToString();
                        results.Add((null, bookNum, date));
                    }
                    else
                    {
                        // Handle GR document logic
                        var transOrders = document["TRANSORDER_P_SUBFORM"]?.ToList();
                        if (transOrders == null)
                        {
                            return new List<(string PackCode, string BookNum, string Date)>();
                        }
                        // Find all matching PARTNAME and QUANT
                        var matchingOrders = transOrders.Where(t => t["PARTNAME"].ToString() == partName && int.Parse(t["TQUANT"].ToString()) == quant).ToList();
                        foreach (var matchingOrder in matchingOrders)
                        {
                            string packCode = matchingOrder["PACKCODE"]?.ToString();
                            string bookNum = document["BOOKNUM"]?.ToString();
                            string date = await FetchUDateAsync(logDocNo);
                            results.Add((packCode, bookNum, date));
                        }
                    }
                    return results;
                }
                catch (HttpRequestException ex)
                {
                    AppendLog($"Request error: {ex.Message}\n", Color.Red);
                    return new List<(string PackCode, string BookNum, string Date)>();
                }
                catch (Exception ex)
                {
                    AppendLog($"Request error: {ex.Message}\n", Color.Red);
                    return new List<(string PackCode, string BookNum, string Date)>();
                }
            }
        }
        public async Task<string> FetchUDateAsync(string docNo)
        {
            string uDate = null;
            // Log the document number for debugging
            //txtLog.SelectionColor = Color.Blue; // Set the color to blue
            //AppendLog($"Document Number: '{docNo}'\n");
            //txtLog.ScrollToCaret();
            if (docNo.StartsWith("ROB"))
            {
                // Fetch UDATE from SERIAL
                string url = $"{baseUrl}/SERIAL?$filter=SERIALNAME eq '{docNo}'";
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers if needed
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        // Set the Authorization header



                        string usedUser = ApiHelper.AuthenticateClient(client);
                        //AppendLog($"User used: {usedUser}\n");

                        // Make the HTTP GET request
                        HttpResponseMessage response = await client.GetAsync(url);
                        response.EnsureSuccessStatusCode();
                        // Read the response content
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Parse the JSON response
                        var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                        var serial = apiResponse["value"].FirstOrDefault();
                        if (serial != null)
                        {
                            AppendLog($"Data for SERIALNAME: {serial}\n");
                            uDate = serial["UDATE"]?.ToString();
                            if (uDate == null)
                            {
                                AppendLog($"UDATE is null for SERIALNAME: {docNo}\n", Color.Red);
                            }
                        }
                        else
                        {
                            AppendLog($"No serial found for SERIALNAME: {docNo}\n", Color.Red);
                        }
                    }
                    catch (HttpRequestException ex)
                    {

                        AppendLog($"Request error: {ex.Message}\n", Color.Red);

                    }
                    catch (Exception ex)
                    {
                        AppendLog($"Request error: {ex.Message}\n", Color.Red);

                    }
                }
            }
            else if (docNo.StartsWith("GR"))
            {
                // Fetch UDATE from DOCUMENTS_P
                string url = $"{baseUrl}/DOCUMENTS_P?$filter=DOCNO eq '{docNo}'";
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers if needed
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        // Set the Authorization header




                        string usedUser = ApiHelper.AuthenticateClient(client);
                        //AppendLog($"User used: {usedUser}\n");

                        // Make the HTTP GET request
                        HttpResponseMessage response = await client.GetAsync(url);
                        response.EnsureSuccessStatusCode();
                        // Read the response content
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Parse the JSON response
                        var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                        var document = apiResponse["value"].FirstOrDefault();
                        if (document != null)
                        {
                            uDate = document["UDATE"]?.ToString();
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        AppendLog($"Request error: {ex.Message}\n", Color.Red);

                    }
                    catch (Exception ex)
                    {
                        AppendLog($"Request error: {ex.Message}\n", Color.Red);

                    }
                }
            }
            else if (docNo.StartsWith("WR"))
            {
                // Fetch UDATE from DOCUMENTS_P
                string url = $"{baseUrl}/DOCUMENTS_T?$filter=DOCNO eq '{docNo}'";
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        // Set the request headers if needed
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        string usedUser = ApiHelper.AuthenticateClient(client);
                        //AppendLog($"User used: {usedUser}\n");


                        // Make the HTTP GET request
                        HttpResponseMessage response = await client.GetAsync(url);
                        response.EnsureSuccessStatusCode();
                        // Read the response content
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Parse the JSON response
                        var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                        var document = apiResponse["value"].FirstOrDefault();
                        if (document != null)
                        {
                            uDate = document["UDATE"]?.ToString();
                            //AppendLog($"Data for DOCNO: {document} UDATE: {uDate} \n");
                        }
                    }
                    catch (HttpRequestException ex)
                    {

                        AppendLog($"Request error: {ex.Message}\n", Color.Red);

                    }
                    catch (Exception ex)
                    {

                        AppendLog($"Request error: {ex.Message}\n", Color.Red);

                    }
                }
            }
            else
            {
                AppendLog($"Unhandled document type for DOCNO: {docNo}\n", Color.Orange);

            }
            return uDate;
        }


        //private async void textBox6_KeyUp_1(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
        //    {
        //        string filterText = txtbFilterIPN.Text.Trim();

        //        if (e.KeyCode == Keys.Escape)
        //        {
        //            txtbFilterIPN.Clear();
        //            filterText = string.Empty;
        //        }

        //        if (string.IsNullOrEmpty(filterText))
        //        {
        //            dataView.RowFilter = string.Empty;
        //        }
        //        else
        //        {
        //            // Escape single quotes to prevent ADO.NET syntax injection crashes
        //            string sanitized = filterText.Replace("'", "''");
        //            dataView.RowFilter = $"PARTNAME LIKE '%{sanitized}%'";
        //        }

        //        ColorTheRows(dataGridView1);

        //        // Fetch MFPNs for the filtered rows now visible on-screen
        //        await FetchMfpnForVisibleRowsAsync();

        //        e.Handled = true;
        //        e.SuppressKeyPress = true;
        //    }
        //}


        private async void textBox6_KeyUp_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Escape) return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            // Handle Escape: reset view and wipe rows
            if (e.KeyCode == Keys.Escape)
            {
                txtbFilterIPN.Clear();
                dataView.RowFilter = string.Empty;
                dataTable.Rows.Clear();
                ColorTheRows(dataGridView1);
                return;
            }

            string filterText = txtbFilterIPN.Text.Trim();
            if (string.IsNullOrEmpty(filterText))
            {
                dataView.RowFilter = string.Empty;
                return;
            }

            if (cmbWarehouseList.SelectedItem == null)
            {
                MessageBox.Show("Please select a target warehouse first.", "Warehouse Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedWarehouse = cmbWarehouseList.SelectedItem.ToString().Split(' ')[0];
            string sanitized = filterText.Replace("'", "''");

            // 1. Check if the part was already fetched into local memory
            DataRow[] localMatches = dataTable.Select($"PARTNAME LIKE '%{sanitized}%'");

            if (localMatches.Length > 0)
            {
                // Zero API calls: filter existing rows in memory
                dataView.RowFilter = $"PARTNAME LIKE '%{sanitized}%'";
                ColorTheRows(dataGridView1);
                await FetchMfpnForVisibleRowsAsync();
            }
            else
            {
                // 2. Not in memory: query Priority explicitly for this part and its balance
                dataView.RowFilter = string.Empty;
                await ExecuteTargetedLookupAsync(filterText, selectedWarehouse);
                await FetchMfpnForVisibleRowsAsync();
            }
        }


        //private async Task ExecuteTargetedLookupAsync(string input, string selectedWarehouse)
        //{
        //    AppendLog($"Searching parts for warehouse '{selectedWarehouse}' matching '{input}'...\n");

        //    try
        //    {
        //        // -------------------------------------------------------------
        //        // STEP 1: Construct Prefix-Scoped Wildcard Filter
        //        // -------------------------------------------------------------
        //        string cleanInput = input.Trim();

        //        // If the user already typed or scanned the warehouse prefix (e.g. 'RAD_'), strip it 
        //        // to avoid producing double prefixes like 'RAD_RAD_...'
        //        if (cleanInput.StartsWith($"{selectedWarehouse}_", StringComparison.OrdinalIgnoreCase))
        //        {
        //            cleanInput = cleanInput.Substring($"{selectedWarehouse}_".Length).Trim();
        //        }
        //        else if (cleanInput.StartsWith(selectedWarehouse, StringComparison.OrdinalIgnoreCase))
        //        {
        //            cleanInput = cleanInput.Substring(selectedWarehouse.Length).TrimStart('_').Trim();
        //        }

        //        // Form pattern: RAD*{cleanInput}*
        //        // Matches anything starting with the warehouse prefix containing the user's input
        //        string filterPattern = $"{selectedWarehouse}*{cleanInput}*";
        //        string escapedFilter = Uri.EscapeDataString(filterPattern);

        //        // Targeted LOGPART query bounded strictly to this warehouse prefix
        //        string partUrl = $"{baseUrl}/LOGPART?$select=PART,PARTNAME,PARTDES" +
        //                         $"&$filter=PARTNAME eq '{escapedFilter}'and TYPE eq 'R'" +
        //                         $"&$top=50";

        //        using var partRequest = new HttpRequestMessage(HttpMethod.Get, partUrl);
        //        partRequest.Headers.Accept.Clear();
        //        partRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //        ApiHelper.AuthenticateClient(partRequest);

        //        using var partResponse = await _sharedHttpClient.SendAsync(partRequest, HttpCompletionOption.ResponseHeadersRead);
        //        partResponse.EnsureSuccessStatusCode();

        //        string partJson = await partResponse.Content.ReadAsStringAsync();
        //        var partRoot = JObject.Parse(partJson);
        //        var matchedItems = partRoot["value"] as JArray ?? new JArray();

        //        // Fallback: If not found in LOGPART by IPN, search PARTMNFONE by MFPN
        //        // while still ensuring the parent PARTNAME belongs to this warehouse
        //        if (matchedItems.Count == 0)
        //        {
        //            string mfpnPattern = $"*{cleanInput}*";
        //            string mfpnUrl = $"{baseUrl}/PARTMNFONE?$select=PART,PARTNAME,MNFCTRNAME,MNFCTRPARTNAME" +
        //                             $"&$filter=startswith(PARTNAME, '{Uri.EscapeDataString(selectedWarehouse)}') and " +
        //                             $"MNFCTRPARTNAME eq '{Uri.EscapeDataString(mfpnPattern)}'" +
        //                             $"&$top=50";

        //            using var mfpnRequest = new HttpRequestMessage(HttpMethod.Get, mfpnUrl);
        //            mfpnRequest.Headers.Accept.Clear();
        //            mfpnRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //            ApiHelper.AuthenticateClient(mfpnRequest);

        //            using var mfpnResponse = await _sharedHttpClient.SendAsync(mfpnRequest, HttpCompletionOption.ResponseHeadersRead);
        //            if (mfpnResponse.IsSuccessStatusCode)
        //            {
        //                string mfpnJson = await mfpnResponse.Content.ReadAsStringAsync();
        //                var mfpnRoot = JObject.Parse(mfpnJson);
        //                matchedItems = mfpnRoot["value"] as JArray ?? new JArray();
        //            }
        //        }

        //        if (matchedItems.Count == 0)
        //        {
        //            MessageBox.Show($"No parts found in {selectedWarehouse} matching '{input}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            return;
        //        }

        //        // -------------------------------------------------------------
        //        // STEP 2: On-Demand Balance Query (WARHSBAL) for Resolved Parts
        //        // -------------------------------------------------------------
        //        dataTable.Rows.Clear();

        //        foreach (var item in matchedItems)
        //        {
        //            string partName = item.Value<string>("PARTNAME") ?? string.Empty;
        //            int partId = item.Value<int?>("PART") ?? 0;
        //            string partDes = item.Value<string>("PARTDES")
        //                             ?? (item["MNFCTRPARTNAME"] != null ? $"[MFPN: {item.Value<string>("MNFCTRPARTNAME")}]" : string.Empty);

        //            // Fetch balance strictly for this part inside the active warehouse
        //            string balanceUrl = $"{baseUrl}/WARHSBAL?$select=PARTNAME,WARHSNAME,TQUANT,CDATE" +
        //                                $"&$filter=PARTNAME eq '{Uri.EscapeDataString(partName)}' and WARHSNAME eq '{Uri.EscapeDataString(selectedWarehouse)}'";

        //            using var balReq = new HttpRequestMessage(HttpMethod.Get, balanceUrl);
        //            balReq.Headers.Accept.Clear();
        //            balReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //            ApiHelper.AuthenticateClient(balReq);

        //            using var balResp = await _sharedHttpClient.SendAsync(balReq, HttpCompletionOption.ResponseHeadersRead);

        //            int currentStock = 0;
        //            string lastDate = string.Empty;

        //            if (balResp.IsSuccessStatusCode)
        //            {
        //                string balJson = await balResp.Content.ReadAsStringAsync();
        //                var balRoot = JObject.Parse(balJson);
        //                var balItems = balRoot["value"] as JArray;

        //                if (balItems != null && balItems.Count > 0)
        //                {
        //                    currentStock = balItems.Sum(b => b.Value<int?>("TQUANT") ?? 0);
        //                    string rawDate = balItems[0].Value<string>("CDATE");
        //                    if (!string.IsNullOrEmpty(rawDate))
        //                    {
        //                        lastDate = rawDate.Length >= 10 ? rawDate.Substring(0, 10) : rawDate;
        //                    }
        //                }
        //            }

        //            // Populate row ready for receiving
        //            dataTable.Rows.Add(partName, string.Empty, partDes, currentStock, lastDate, partId);
        //        }

        //        ColorTheRows(dataGridView1);
        //        AppendLog($"Found {matchedItems.Count} item(s) for {selectedWarehouse}.\n");
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendLog($"Lookup failed: {ex.Message}\n");
        //    }
        //}

        bool _isSearching = false;
        //private async Task ExecuteTargetedLookupAsync(string input, string selectedWarehouse)
        //{
        //    if (_isSearching) return;
        //    _isSearching = true;

        //    try
        //    {
        //        string cleanInput = input.Trim();

        //        // Guard against bare wildcards triggering mass lookups
        //        if (cleanInput == "*" || string.IsNullOrWhiteSpace(cleanInput))
        //        {
        //            MessageBox.Show("Please enter at least one character or number to search.", "Search Term Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            return;
        //        }

        //        AppendLog($"Searching parts for warehouse '{selectedWarehouse}' matching '{cleanInput}'...\n",color:Color.Orange);

        //        // Strip warehouse prefix if already typed or scanned by operator
        //        if (cleanInput.StartsWith($"{selectedWarehouse}_", StringComparison.OrdinalIgnoreCase))
        //        {
        //            cleanInput = cleanInput.Substring($"{selectedWarehouse}_".Length).Trim();
        //        }
        //        else if (cleanInput.StartsWith(selectedWarehouse, StringComparison.OrdinalIgnoreCase))
        //        {
        //            cleanInput = cleanInput.Substring(selectedWarehouse.Length).TrimStart('_').Trim();
        //        }

        //        string filterPattern = $"{selectedWarehouse}*{cleanInput}*";
        //        string escapedFilter = Uri.EscapeDataString(filterPattern);

        //        // -------------------------------------------------------------
        //        // STEP 1: Search Part Catalog (LOGPART) - Capped to Top 25 Raw items
        //        // -------------------------------------------------------------
        //        string partUrl = $"{baseUrl}/LOGPART?$select=PART,PARTNAME,PARTDES,TYPE" +
        //                         $"&$filter=PARTNAME eq '{escapedFilter}' and TYPE eq 'R'" +
        //                         $"&$top=25";

        //        using var partRequest = new HttpRequestMessage(HttpMethod.Get, partUrl);
        //        partRequest.Headers.Accept.Clear();
        //        partRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //        ApiHelper.AuthenticateClient(partRequest);

        //        using var partResponse = await _sharedHttpClient.SendAsync(partRequest, HttpCompletionOption.ResponseHeadersRead);

        //        JArray matchedItems = new JArray();

        //        if (partResponse.IsSuccessStatusCode)
        //        {
        //            string partJson = await partResponse.Content.ReadAsStringAsync();
        //            var partRoot = JObject.Parse(partJson);
        //            matchedItems = partRoot["value"] as JArray ?? new JArray();
        //        }

        //        // Fallback: Check manufacturer part numbers (PARTMNFONE) - Capped to Top 25
        //        if (matchedItems.Count == 0)
        //        {
        //            string mfpnPattern = $"*{cleanInput}*";
        //            string mfpnUrl = $"{baseUrl}/PARTMNFONE?$select=PART,PARTNAME,MNFCTRNAME,MNFCTRPARTNAME" +
        //                             $"&$filter=startswith(PARTNAME, '{Uri.EscapeDataString(selectedWarehouse)}') and " +
        //                             $"MNFCTRPARTNAME eq '{Uri.EscapeDataString(mfpnPattern)}'" +
        //                             $"&$top=50";

        //            using var mfpnRequest = new HttpRequestMessage(HttpMethod.Get, mfpnUrl);
        //            mfpnRequest.Headers.Accept.Clear();
        //            mfpnRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //            ApiHelper.AuthenticateClient(mfpnRequest);

        //            using var mfpnResponse = await _sharedHttpClient.SendAsync(mfpnRequest, HttpCompletionOption.ResponseHeadersRead);
        //            if (mfpnResponse.IsSuccessStatusCode)
        //            {
        //                string mfpnJson = await mfpnResponse.Content.ReadAsStringAsync();
        //                var mfpnRoot = JObject.Parse(mfpnJson);
        //                matchedItems = mfpnRoot["value"] as JArray ?? new JArray();
        //            }
        //        }

        //        if (matchedItems.Count == 0)
        //        {
        //            MessageBox.Show($"No raw parts found in {selectedWarehouse} matching '{input}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            return;
        //        }

        //        // Deduplicate distinct parts (guards against multiple revisions/records per PARTNAME)
        //        var distinctParts = matchedItems
        //            .GroupBy(item => item.Value<string>("PARTNAME"))
        //            .Select(g => g.First())
        //            .ToList();

        //        // -------------------------------------------------------------
        //        // STEP 2: On-Demand Balance Query (WARHSBAL) for Resolved Parts
        //        // -------------------------------------------------------------
        //        dataTable.Rows.Clear();

        //        foreach (var item in distinctParts)
        //        {
        //            string partName = item.Value<string>("PARTNAME") ?? string.Empty;
        //            int partId = item.Value<int?>("PART") ?? 0;
        //            string partDes = item.Value<string>("PARTDES")
        //                             ?? (item["MNFCTRPARTNAME"] != null ? $"[MFPN: {item.Value<string>("MNFCTRPARTNAME")}]" : string.Empty);

        //            string balanceUrl = $"{baseUrl}/WARHSBAL?$select=PARTNAME,WARHSNAME,TBALANCE,CDATE" +
        //                                $"&$filter=PARTNAME eq '{Uri.EscapeDataString(partName)}' and WARHSNAME eq '{Uri.EscapeDataString(selectedWarehouse)}'";

        //            using var balReq = new HttpRequestMessage(HttpMethod.Get, balanceUrl);
        //            balReq.Headers.Accept.Clear();
        //            balReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //            ApiHelper.AuthenticateClient(balReq);

        //            using var balResp = await _sharedHttpClient.SendAsync(balReq, HttpCompletionOption.ResponseHeadersRead);

        //            int currentStock = 0;
        //            string lastDate = string.Empty;

        //            if (balResp.IsSuccessStatusCode)
        //            {
        //                string balJson = await balResp.Content.ReadAsStringAsync();
        //                var balRoot = JObject.Parse(balJson);
        //                var balItems = balRoot["value"] as JArray;

        //                if (balItems != null && balItems.Count > 0)
        //                {
        //                    currentStock = balItems.Sum(b => b.Value<int?>("TBALANCE") ?? 0);
        //                    string rawDate = balItems[0].Value<string>("CDATE");
        //                    if (!string.IsNullOrEmpty(rawDate))
        //                    {
        //                        lastDate = rawDate.Length >= 10 ? rawDate.Substring(0, 10) : rawDate;
        //                    }
        //                }
        //            }

        //            dataTable.Rows.Add(partName, string.Empty, partDes, currentStock, lastDate, partId);
        //        }

        //        ColorTheRows(dataGridView1);
        //        AppendLog($"Found {distinctParts.Count} item(s) for {selectedWarehouse}. Standing by.\n",color:Color.LimeGreen);
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendLog($"Lookup failed: {ex.Message}\n");
        //    }
        //    finally
        //    {
        //        _isSearching = false;
        //    }
        //}


        private async Task ExecuteTargetedLookupAsync(string input, string selectedWarehouse)
        {
            if (_isSearching) return;
            _isSearching = true;

            try
            {
                string cleanInput = input.Trim();

                // Guard against bare wildcards triggering mass lookups
                if (cleanInput == "*" || string.IsNullOrWhiteSpace(cleanInput))
                {
                    MessageBox.Show("Please enter at least one character or number to search.", "Search Term Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                AppendLog($"Searching parts for warehouse '{selectedWarehouse}' matching '{cleanInput}'...\n", color: Color.Orange);

                // Strip warehouse prefix if already typed or scanned by operator
                if (cleanInput.StartsWith($"{selectedWarehouse}_", StringComparison.OrdinalIgnoreCase))
                {
                    cleanInput = cleanInput.Substring($"{selectedWarehouse}_".Length).Trim();
                }
                else if (cleanInput.StartsWith(selectedWarehouse, StringComparison.OrdinalIgnoreCase))
                {
                    cleanInput = cleanInput.Substring(selectedWarehouse.Length).TrimStart('_').Trim();
                }

                string filterPattern = $"{selectedWarehouse}*{cleanInput}*";
                string escapedFilter = Uri.EscapeDataString(filterPattern);

                // -------------------------------------------------------------
                // STEP 1: Search Part Catalog (LOGPART) - Capped to Top 25 Raw items
                // -------------------------------------------------------------
                string partUrl = $"{baseUrl}/LOGPART?$select=PART,PARTNAME,PARTDES,TYPE" +
                                 $"&$filter=PARTNAME eq '{escapedFilter}' and TYPE eq 'R'" +
                                 $"&$top=25";

                using var partRequest = new HttpRequestMessage(HttpMethod.Get, partUrl);
                partRequest.Headers.Accept.Clear();
                partRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                ApiHelper.AuthenticateClient(partRequest);

                using var partResponse = await _sharedHttpClient.SendAsync(partRequest, HttpCompletionOption.ResponseHeadersRead);

                JArray matchedItems = new JArray();

                if (partResponse.IsSuccessStatusCode)
                {
                    string partJson = await partResponse.Content.ReadAsStringAsync();
                    var partRoot = JObject.Parse(partJson);
                    matchedItems = partRoot["value"] as JArray ?? new JArray();
                }

                // Fallback: Check manufacturer part numbers (PARTMNFONE) - Capped to Top 50
                if (matchedItems.Count == 0)
                {
                    string mfpnPattern = $"*{cleanInput}*";
                    string mfpnUrl = $"{baseUrl}/PARTMNFONE?$select=PART,PARTNAME,MNFCTRNAME,MNFCTRPARTNAME" +
                                     $"&$filter=startswith(PARTNAME, '{Uri.EscapeDataString(selectedWarehouse)}') and " +
                                     $"MNFCTRPARTNAME eq '{Uri.EscapeDataString(mfpnPattern)}'" +
                                     $"&$top=50";

                    using var mfpnRequest = new HttpRequestMessage(HttpMethod.Get, mfpnUrl);
                    mfpnRequest.Headers.Accept.Clear();
                    mfpnRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    ApiHelper.AuthenticateClient(mfpnRequest);

                    using var mfpnResponse = await _sharedHttpClient.SendAsync(mfpnRequest, HttpCompletionOption.ResponseHeadersRead);
                    if (mfpnResponse.IsSuccessStatusCode)
                    {
                        string mfpnJson = await mfpnResponse.Content.ReadAsStringAsync();
                        var mfpnRoot = JObject.Parse(mfpnJson);
                        matchedItems = mfpnRoot["value"] as JArray ?? new JArray();
                    }
                }

                if (matchedItems.Count == 0)
                {
                    MessageBox.Show($"No raw parts found in {selectedWarehouse} matching '{input}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AppendLog($"No raw parts found in {selectedWarehouse} matching '{input}'.\n", color: Color.Red);
                    txtbFilterIPN.Clear();
                    txtbFilterIPN.Focus();
                    return;
                }

                // Deduplicate distinct parts (guards against multiple revisions/records per PARTNAME)
                var distinctParts = matchedItems
                    .GroupBy(item => item.Value<string>("PARTNAME"))
                    .Select(g => g.First())
                    .ToList();

                // -------------------------------------------------------------
                // STEP 2: Scoped Warehouse Balance via WAREHOUSES Subform
                // -------------------------------------------------------------
                dataTable.Rows.Clear();

                // Construct an OR filter for all resolved parts to fetch balances in ONE request
                string subFilter = string.Join(" or ", distinctParts.Select(p => $"PARTNAME eq '{Uri.EscapeDataString(p.Value<string>("PARTNAME") ?? string.Empty)}'"));

                string whBalUrl = $"{baseUrl}/WAREHOUSES?$select=WARHSNAME" +
                                  $"&$filter=WARHSNAME eq '{Uri.EscapeDataString(selectedWarehouse)}'" +
                                  $"&$expand=WARHSBAL_SUBFORM($filter={subFilter};$select=PARTNAME,TBALANCE,BALANCE,CDATE)";

                using var whBalReq = new HttpRequestMessage(HttpMethod.Get, whBalUrl);
                whBalReq.Headers.Accept.Clear();
                whBalReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                ApiHelper.AuthenticateClient(whBalReq);

                using var whBalResp = await _sharedHttpClient.SendAsync(whBalReq, HttpCompletionOption.ResponseHeadersRead);

                Dictionary<string, (int Balance, string Date)> balanceLookup = new Dictionary<string, (int, string)>(StringComparer.OrdinalIgnoreCase);

                if (whBalResp.IsSuccessStatusCode)
                {
                    string whJson = await whBalResp.Content.ReadAsStringAsync();
                    var whRoot = JObject.Parse(whJson);
                    var whList = whRoot["value"] as JArray;

                    if (whList != null && whList.Count > 0)
                    {
                        var subform = whList[0]["WARHSBAL_SUBFORM"] as JArray;
                        if (subform != null)
                        {
                            var groupedBalances = subform
                                .GroupBy(b => b.Value<string>("PARTNAME") ?? string.Empty);

                            foreach (var grp in groupedBalances)
                            {
                                int totalQty = grp.Sum(b => b.Value<int?>("TBALANCE") ?? b.Value<int?>("BALANCE") ?? 0);
                                string rawDate = grp.Select(b => b.Value<string>("CDATE")).FirstOrDefault(d => !string.IsNullOrEmpty(d)) ?? string.Empty;
                                string dateStr = rawDate.Length >= 10 ? rawDate.Substring(0, 10) : rawDate;

                                balanceLookup[grp.Key] = (totalQty, dateStr);
                            }
                        }
                    }
                }

                // Populate the DataTable
                foreach (var item in distinctParts)
                {
                    string partName = item.Value<string>("PARTNAME") ?? string.Empty;
                    int partId = item.Value<int?>("PART") ?? 0;
                    string partDes = item.Value<string>("PARTDES")
                                     ?? (item["MNFCTRPARTNAME"] != null ? $"[MFPN: {item.Value<string>("MNFCTRPARTNAME")}]" : string.Empty);

                    int currentStock = 0;
                    string lastDate = string.Empty;

                    if (balanceLookup.TryGetValue(partName, out var balInfo))
                    {
                        currentStock = balInfo.Balance;
                        lastDate = balInfo.Date;
                    }

                    dataTable.Rows.Add(partName, string.Empty, partDes, currentStock, lastDate, partId);
                }

                ColorTheRows(dataGridView1);
                AppendLog($"Found {distinctParts.Count} item(s) for {selectedWarehouse}. Standing by.\n", color: Color.LimeGreen);
            }
            catch (Exception ex)
            {
                AppendLog($"Lookup failed: {ex.Message}\n");
            }
            finally
            {
                _isSearching = false;
            }
        }


        //private async void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    //MessageBox.Show("Print stickers from Stock Movements list  >>>>");

        //    if (e.RowIndex < 0) return; // Ensure row index is valid

        //    var selectedRow = dataGridView1.Rows[e.RowIndex];
        //    var partName = selectedRow.Cells["PARTNAME"]?.Value?.ToString();
        //    if (string.IsNullOrWhiteSpace(partName)) return;

        //    string logPartUrl = $"{baseUrl}/LOGPART?$filter=PARTNAME eq '{Uri.EscapeDataString(partName)}'&$expand=PARTTRANSLAST2_SUBFORM($top=50;$orderby=CURDATE desc;)";

        //    try
        //    {
        //        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        //        string logPartResponseBody = await ExecuteWithPooledClientAsync(async client =>
        //        {
        //            using var response = await client.GetAsync(logPartUrl);
        //            response.EnsureSuccessStatusCode();
        //            return await response.Content.ReadAsStringAsync();
        //        });

        //        stopwatch.Stop();
        //        UpdatePing(stopwatch.ElapsedMilliseconds);

        //        var logPartApiResponse = JsonConvert.DeserializeObject<LogPartApiResponse>(logPartResponseBody);
        //        if (logPartApiResponse?.value == null || logPartApiResponse.value.Count == 0)
        //        {
        //            MessageBox.Show("No stock movements found for the selected part.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            return;
        //        }

        //        // Initialize Grid 2 Structure
        //        InitializeMovementsGrid();

        //        var validDocNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //        // Populate initial movement records
        //        foreach (var logPart in logPartApiResponse.value)
        //        {
        //            if (logPart.PARTTRANSLAST2_SUBFORM == null) continue;

        //            foreach (var trans in logPart.PARTTRANSLAST2_SUBFORM)
        //            {
        //                if (trans.DOCDES != "קיזוז אוטומטי" && trans.DOCDES != "חשבוניות מס" && trans.TOWARHSNAME != "666")
        //                {
        //                    dataGridView2.Rows.Add("", trans.LOGDOCNO, trans.DOCDES, trans.SUPCUSTNAME, "", trans.TQUANT, "");
        //                    if (!string.IsNullOrWhiteSpace(trans.LOGDOCNO))
        //                    {
        //                        validDocNumbers.Add(trans.LOGDOCNO);
        //                    }
        //                }
        //            }
        //        }

        //        groupBox4.Text = $"Stock Movements for {partName}";
        //        ColorTheRows2(dataGridView2);

        //        // Enrich only the retrieved unique documents in bulk
        //        if (validDocNumbers.Count > 0)
        //        {
        //            await EnrichGridBatchedAsync(partName, validDocNumbers.ToList());
        //        }
        //    }
        //    catch (HttpRequestException ex)
        //    {
        //        AppendLog($"Request error: {ex.Message}", Color.Red);
        //    }
        //    catch (Exception ex)
        //    {
        //        if (txtLog != null && !txtLog.IsDisposed)
        //        {
        //            AppendLog($"Processing error: {ex.Message}", Color.Red);
        //        }
        //    }
        //}



        //private async void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0) return;

        //    var selectedRow = dataGridView1.Rows[e.RowIndex];
        //    var partName = selectedRow.Cells["PARTNAME"]?.Value?.ToString();
        //    if (string.IsNullOrWhiteSpace(partName)) return;

        //    // 1. Grab target live warehouse balance if column exists in Grid 1 (BOM / Part list)
        //    int targetBalance = -1; // -1 indicates unknown/not provided
        //    if (dataGridView1.Columns.Contains("TBALANCE") && selectedRow.Cells["TBALANCE"]?.Value != null)
        //    {
        //        int.TryParse(selectedRow.Cells["TBALANCE"].Value.ToString(), out targetBalance);
        //    }
        //    else if (dataGridView1.Columns.Contains("BALANCE") && selectedRow.Cells["BALANCE"]?.Value != null)
        //    {
        //        int.TryParse(selectedRow.Cells["BALANCE"].Value.ToString(), out targetBalance);
        //    }

        //    InitializeMovementsGrid();
        //    InitializeInStockGrid(); // Initializes dgvINSTOCKONLY columns and formatting

        //    dataGridView2.Rows.Clear();
        //    dgvINSTOCKONLY.Rows.Clear();

        //    // =========================================================================
        //    // API CALL 1: Pull transaction history (Single roundtrip)
        //    // =========================================================================
        //    string logPartUrl = $"{baseUrl}/LOGPART?$filter=PARTNAME eq '{Uri.EscapeDataString(partName)}'" +
        //                        $"&$expand=PARTTRANSLAST2_SUBFORM($top=100;$orderby=CURDATE desc)";

        //    try
        //    {
        //        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        //        string logPartResponseBody = await ExecuteWithPooledClientAsync(async client =>
        //        {
        //            using var response = await client.GetAsync(logPartUrl);
        //            response.EnsureSuccessStatusCode();
        //            return await response.Content.ReadAsStringAsync();
        //        });

        //        stopwatch.Stop();
        //        UpdatePing(stopwatch.ElapsedMilliseconds);

        //        var logPartApiResponse = JsonConvert.DeserializeObject<LogPartApiResponse>(logPartResponseBody);
        //        var movements = logPartApiResponse?.value?.FirstOrDefault()?.PARTTRANSLAST2_SUBFORM;

        //        if (movements == null || movements.Count == 0)
        //        {
        //            AppendLog($"No stock movements found for {partName}.", Color.Yellow);
        //            return;
        //        }

        //        // =========================================================================
        //        // STEP 1: Populate Audit History Grid (dataGridView2) & Split Inflow / Outflow
        //        // =========================================================================
        //        var receiptBuckets = new List<(PartTransLast2 Trans, int RemainingQty)>();
        //        var issueBuckets = new List<(PartTransLast2 Trans, int RemainingQty)>();

        //        foreach (var trans in movements)
        //        {
        //            string docNo = trans.LOGDOCNO?.Trim() ?? "";
        //            if (string.IsNullOrEmpty(docNo)) continue;

        //            bool isIC = docNo.StartsWith("IC", StringComparison.OrdinalIgnoreCase);
        //            if (!isIC)
        //            {
        //                if (trans.DOCDES == "קיזוז אוטומטי" || trans.DOCDES == "חשבוניות מס")
        //                    continue;
        //            }

        //            // Exclude quarantine warehouse 666
        //            if (trans.TOWARHSNAME == "666")
        //                continue;

        //            if (isIC)
        //            {
        //                trans.TQUANT = Math.Abs(trans.TQUANT);
        //            }

        //            // Populate the historical ledger grid directly — ZERO enrichment calls!
        //            dataGridView2.Rows.Add(
        //                trans.CURDATE?.ToString() ?? "",
        //                trans.LOGDOCNO,
        //                trans.DOCDES,
        //                trans.SUPCUSTNAME,
        //                "", // BOOKNUM (Not needed for historical ledger)
        //                trans.TQUANT,
        //                ""  // PACK (Not needed for historical ledger)
        //            );

        //            int qty = (int)trans.TQUANT;
        //            if (qty <= 0) continue;

        //            // Separate incoming receipts vs outgoing issues
        //            if (docNo.StartsWith("ROB", StringComparison.OrdinalIgnoreCase) ||
        //                isIC ||
        //                docNo.StartsWith("WR", StringComparison.OrdinalIgnoreCase) ||
        //                docNo.StartsWith("SH", StringComparison.OrdinalIgnoreCase))
        //            {
        //                issueBuckets.Add((trans, qty));
        //            }
        //            else if (docNo.StartsWith("GR", StringComparison.OrdinalIgnoreCase))
        //            {
        //                receiptBuckets.Add((trans, qty));
        //            }
        //        }

        //        groupBox4.Text = $"Stock Movements for {partName} ({dataGridView2.Rows.Count})";
        //        ColorTheRows2(dataGridView2);

        //        // Short-circuit if known balance is already 0
        //        if (targetBalance == 0)
        //        {
        //            AppendLog($"Live balance is 0. No physical packages on shelf.", Color.LimeGreen);
        //            return;
        //        }

        //        // =========================================================================
        //        // STEP 2: Intelligent Stock Reconciliation (Exact Match + FIFO Drain)
        //        // =========================================================================

        //        // PASS 1: Exact Quantity Matching (Cancels full-reel issues, e.g. 5000 -> 5000)
        //        for (int i = 0; i < issueBuckets.Count; i++)
        //        {
        //            if (issueBuckets[i].RemainingQty == 0) continue;

        //            for (int r = 0; r < receiptBuckets.Count; r++)
        //            {
        //                if (receiptBuckets[r].RemainingQty == issueBuckets[i].RemainingQty)
        //                {
        //                    receiptBuckets[r] = (receiptBuckets[r].Trans, 0);
        //                    issueBuckets[i] = (issueBuckets[i].Trans, 0);
        //                    break;
        //                }
        //            }
        //        }

        //        // PASS 2: FIFO Partial Drain (Splits and partial issues)
        //        for (int i = 0; i < issueBuckets.Count; i++)
        //        {
        //            int currentIssueRemaining = issueBuckets[i].RemainingQty;
        //            if (currentIssueRemaining == 0) continue;

        //            for (int r = 0; r < receiptBuckets.Count; r++)
        //            {
        //                if (currentIssueRemaining == 0) break;
        //                if (receiptBuckets[r].RemainingQty == 0) continue;

        //                if (receiptBuckets[r].RemainingQty <= currentIssueRemaining)
        //                {
        //                    currentIssueRemaining -= receiptBuckets[r].RemainingQty;
        //                    receiptBuckets[r] = (receiptBuckets[r].Trans, 0);
        //                }
        //                else
        //                {
        //                    receiptBuckets[r] = (receiptBuckets[r].Trans, receiptBuckets[r].RemainingQty - currentIssueRemaining);
        //                    currentIssueRemaining = 0;
        //                }
        //            }

        //            issueBuckets[i] = (issueBuckets[i].Trans, currentIssueRemaining);
        //        }

        //        var survivingReceipts = receiptBuckets.Where(r => r.RemainingQty > 0).ToList();
        //        if (survivingReceipts.Count == 0)
        //        {
        //            AppendLog("All packages consumed by ledger replay. In-stock is 0.", Color.Yellow);
        //            return;
        //        }

        //        // =========================================================================
        //        // API CALL 2: Fetch Metadata (PACKCODE, BOOKNUM) ONLY for surviving receipts
        //        // =========================================================================
        //        var survivingDocNos = survivingReceipts
        //            .Select(x => x.Trans.LOGDOCNO.Trim())
        //            .Distinct(StringComparer.OrdinalIgnoreCase)
        //            .ToList();

        //        var docData = new Dictionary<string, (string BookNum, string UDate, Dictionary<int, string> Packs)>(StringComparer.OrdinalIgnoreCase);

        //        // Usually survivingDocNos is 1 to 3 documents, so this fires a single tight query
        //        const int batchSize = 30;
        //        for (int i = 0; i < survivingDocNos.Count; i += batchSize)
        //        {
        //            var batch = survivingDocNos.Skip(i).Take(batchSize).ToList();
        //            string docFilter = string.Join(" or ", batch.Select(d => $"DOCNO eq '{Uri.EscapeDataString(d)}'"));
        //            string batchDocUrl = $"{baseUrl}/DOCUMENTS_P?$filter=({docFilter})" +
        //                                 $"&$select=DOCNO,BOOKNUM,UDATE,TOWARHSNAME" +
        //                                 $"&$expand=TRANSORDER_P_SUBFORM($filter=PARTNAME eq '{Uri.EscapeDataString(partName)}';$select=PARTNAME,TQUANT,PACKCODE,WARHSNAME)";

        //            string docResponseBody = await ExecuteWithPooledClientAsync(async client =>
        //            {
        //                using var response = await client.GetAsync(batchDocUrl);
        //                if (!response.IsSuccessStatusCode) return null;
        //                return await response.Content.ReadAsStringAsync();
        //            });

        //            if (!string.IsNullOrEmpty(docResponseBody))
        //            {
        //                var docApiResponse = JsonConvert.DeserializeObject<JObject>(docResponseBody);
        //                var docs = docApiResponse?["value"] as JArray;

        //                if (docs != null)
        //                {
        //                    foreach (var doc in docs)
        //                    {
        //                        string docNo = doc["DOCNO"]?.ToString();
        //                        string bookNum = doc["BOOKNUM"]?.ToString() ?? "";
        //                        string uDate = doc["UDATE"]?.ToString() ?? "";

        //                        var packMap = new Dictionary<int, string>();
        //                        if (doc["TRANSORDER_P_SUBFORM"] is JArray transP)
        //                        {
        //                            foreach (var line in transP)
        //                            {
        //                                int q = line["TQUANT"] != null ? (int)line["TQUANT"] : 0;
        //                                string pCode = line["PACKCODE"]?.ToString() ?? "";
        //                                packMap[q] = pCode;
        //                            }
        //                        }

        //                        docData[docNo] = (bookNum, uDate, packMap);
        //                    }
        //                }
        //            }
        //        }

        //        // =========================================================================
        //        // STEP 3: Populate dgvINSTOCKONLY with surviving physical stock
        //        // =========================================================================
        //        dgvINSTOCKONLY.SuspendLayout();
        //        try
        //        {
        //            foreach (var item in survivingReceipts)
        //            {
        //                string docNo = item.Trans.LOGDOCNO.Trim();
        //                string bookNum = "";
        //                string packCode = "";

        //                if (docData.TryGetValue(docNo, out var meta))
        //                {
        //                    bookNum = meta.BookNum;
        //                    if (meta.Packs.TryGetValue((int)item.Trans.TQUANT, out var foundPack))
        //                    {
        //                        packCode = foundPack;
        //                    }
        //                }

        //                dgvINSTOCKONLY.Rows.Add(
        //                    item.Trans.CURDATE?.ToString() ?? "",
        //                    item.Trans.LOGDOCNO,
        //                    item.Trans.DOCDES,
        //                    item.Trans.SUPCUSTNAME,
        //                    bookNum,
        //                    item.RemainingQty, // Displays the true remaining quantity on this reel/package
        //                    packCode
        //                );
        //            }
        //        }
        //        finally
        //        {
        //            dgvINSTOCKONLY.ResumeLayout();
        //        }

        //        ColorTheRows2(dgvINSTOCKONLY);
        //    }
        //    catch (HttpRequestException ex)
        //    {
        //        AppendLog($"Request error: {ex.Message}", Color.Red);
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendLog($"Stock movement error: {ex.Message}", Color.Red);
        //    }
        //}



        private static DateTime ParsePriorityDate(string dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return DateTime.MinValue;

            if (DateTime.TryParse(dateStr, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal,
                out DateTime parsedUtc))
            {
                return parsedUtc;
            }

            if (DateTime.TryParse(dateStr, out DateTime parsedLocal))
            {
                return parsedLocal;
            }

            return DateTime.MinValue;
        }

        //private static string FormatPriorityDate(string dateStr)
        //{
        //    if (string.IsNullOrWhiteSpace(dateStr)) return "";

        //    DateTime dt = ParsePriorityDate(dateStr);
        //    if (dt == DateTime.MinValue) return dateStr;

        //    // Uniform clean view across all grids: "yyyy-MM-dd HH:mm:ss"
        //    return dt.ToString("yyyy-MM-dd HH:mm:ss");
        //}

        private static string FormatPriorityDate(string dateStr, bool isEndOfDay = false)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return "";

            DateTime dt = ParsePriorityDate(dateStr);
            if (dt == DateTime.MinValue) return dateStr;

            if (isEndOfDay)
            {
                dt = dt.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            return dt.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private async void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var selectedRow = dataGridView1.Rows[e.RowIndex];
            var partName = selectedRow.Cells["PARTNAME"]?.Value?.ToString();
            if (string.IsNullOrWhiteSpace(partName)) return;

            // 1. Grab target live warehouse balance if column exists in Grid 1
            double targetBalance = -1;
            if (dataGridView1.Columns.Contains("TBALANCE") && selectedRow.Cells["TBALANCE"]?.Value != null)
            {
                double.TryParse(selectedRow.Cells["TBALANCE"].Value.ToString(), out targetBalance);
            }
            else if (dataGridView1.Columns.Contains("BALANCE") && selectedRow.Cells["BALANCE"]?.Value != null)
            {
                double.TryParse(selectedRow.Cells["BALANCE"].Value.ToString(), out targetBalance);
            }

            InitializeMovementsGrid();
            InitializeInStockGrid();

            dataGridView2.Rows.Clear();
            dgvINSTOCKONLY.Rows.Clear();

            // =========================================================================
            // API CALL 1: Pull transaction history (Single roundtrip)
            // =========================================================================
            string logPartUrl = $"{baseUrl}/LOGPART?$filter=PARTNAME eq '{Uri.EscapeDataString(partName)}'" +
                                $"&$expand=PARTTRANSLAST2_SUBFORM($orderby=CURDATE desc)";

            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                string logPartResponseBody = await ExecuteWithPooledClientAsync(async client =>
                {
                    using var response = await client.GetAsync(logPartUrl);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                });

                stopwatch.Stop();
                UpdatePing(stopwatch.ElapsedMilliseconds);

                var logPartApiResponse = JsonConvert.DeserializeObject<LogPartApiResponse>(logPartResponseBody);
                var movements = logPartApiResponse?.value?.FirstOrDefault()?.PARTTRANSLAST2_SUBFORM;

                if (movements == null || movements.Count == 0)
                {
                    AppendLog($"No stock movements found for {partName}.", Color.Yellow);
                    return;
                }

                // =========================================================================
                // STEP 1: Populate Audit History Grid & Bucket Partitioning
                // =========================================================================
                var receiptBuckets = new List<(PartTransLast2 Trans, double RemainingQty, DateTime Date)>();
                var issueBuckets = new List<(PartTransLast2 Trans, double RemainingQty, DateTime Date)>();

                DateTime? latestIcDate = null;


                DateTime GetSortDate(PartTransLast2 t)
                {
                    DateTime dt = ParsePriorityDate(t.CURDATE);
                    string doc = t.LOGDOCNO?.Trim() ?? "";
                    if (doc.StartsWith("ROB", StringComparison.OrdinalIgnoreCase))
                    {
                        return dt.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                    }
                    return dt.Date;
                }

                // 1. Order descending (newest on top) before processing
                var orderedMovements = movements.OrderByDescending(GetSortDate).ToList();


                foreach (var trans in orderedMovements) //movements
                {
                    string docNo = trans.LOGDOCNO?.Trim() ?? "";
                    if (string.IsNullOrEmpty(docNo)) continue;

                    bool isIC = docNo.StartsWith("IC", StringComparison.OrdinalIgnoreCase);
                    if (!isIC)
                    {
                        if (trans.DOCDES == "קיזוז אוטומטי" || trans.DOCDES == "חשבוניות מס")
                            continue;
                    }

                    if (trans.TOWARHSNAME == "666")
                        continue;

                    DateTime transDate = ParsePriorityDate(trans.CURDATE);

                    if (isIC && latestIcDate == null)
                    {
                        latestIcDate = transDate;
                    }

                    //// Raw audit log in dataGridView2
                    //dataGridView2.Rows.Add(
                    //    FormatPriorityDate(trans.CURDATE),
                    //    trans.LOGDOCNO,
                    //    trans.DOCDES,
                    //    trans.SUPCUSTNAME,
                    //    trans.BOOKNUM ?? "",
                    //    trans.TQUANT,
                    //    ""
                    //);

                    // Raw audit log in dataGridView2
                    dataGridView2.Rows.Add(
                        FormatPriorityDate(trans.CURDATE),//, isEndOfDay: docNo.StartsWith("ROB", StringComparison.OrdinalIgnoreCase)
                        trans.LOGDOCNO,
                        trans.DOCDES,
                        trans.SUPCUSTNAME,
                        trans.BOOKNUM ?? "",
                        trans.TQUANT,
                        ""
                    );


                    double qty = trans.TQUANT;
                    if (Math.Abs(qty) < 0.0001 || isIC) continue;

                    if (docNo.StartsWith("ROB", StringComparison.OrdinalIgnoreCase) ||
                        docNo.StartsWith("WR", StringComparison.OrdinalIgnoreCase) ||
                        docNo.StartsWith("SH", StringComparison.OrdinalIgnoreCase))
                    {
                        issueBuckets.Add((trans, Math.Abs(qty), transDate));
                    }
                    else if (docNo.StartsWith("GR", StringComparison.OrdinalIgnoreCase))
                    {
                        receiptBuckets.Add((trans, Math.Abs(qty), transDate));
                    }
                }

                groupBox4.Text = $"Stock Movements for {partName} ({dataGridView2.Rows.Count})";
                ColorTheRows2(dataGridView2);

                if (targetBalance == 0)
                {
                    AppendLog($"Live balance is 0. No physical packages on shelf.", Color.LimeGreen);
                    return;
                }

                // =========================================================================
                // STEP 2: Chronological Reconciliation (Respecting Time Causality + IC)
                // =========================================================================

                // 1. Absorb pre-IC receipts
                if (latestIcDate.HasValue)
                {
                    for (int r = 0; r < receiptBuckets.Count; r++)
                    {
                        if (receiptBuckets[r].Date < latestIcDate.Value)
                        {
                            receiptBuckets[r] = (receiptBuckets[r].Trans, 0, receiptBuckets[r].Date);
                        }
                    }
                }

                // 2. Sort issues chronologically (oldest issue drains oldest receipt first)
                issueBuckets = issueBuckets.OrderBy(i => i.Date).ToList();

                // PASS 1: Exact Quantity Match with Causality (receipt.Date <= issue.Date)
                for (int i = 0; i < issueBuckets.Count; i++)
                {
                    if (issueBuckets[i].RemainingQty <= 0) continue;

                    for (int r = 0; r < receiptBuckets.Count; r++)
                    {
                        // CRITICAL: An issue cannot consume inventory that arrives in the future!
                        if (receiptBuckets[r].RemainingQty <= 0) continue;
                        if (receiptBuckets[r].Date > issueBuckets[i].Date) continue;

                        if (Math.Abs(receiptBuckets[r].RemainingQty - issueBuckets[i].RemainingQty) < 0.0001)
                        {
                            receiptBuckets[r] = (receiptBuckets[r].Trans, 0, receiptBuckets[r].Date);
                            issueBuckets[i] = (issueBuckets[i].Trans, 0, issueBuckets[i].Date);
                            break;
                        }
                    }
                }

                // PASS 2: FIFO Partial Drain with Causality (receipt.Date <= issue.Date)
                for (int i = 0; i < issueBuckets.Count; i++)
                {
                    double currentIssueRemaining = issueBuckets[i].RemainingQty;
                    if (currentIssueRemaining <= 0) continue;

                    // Match against oldest receipts first
                    for (int r = receiptBuckets.Count - 1; r >= 0; r--)
                    {
                        if (currentIssueRemaining <= 0) break;
                        if (receiptBuckets[r].RemainingQty <= 0) continue;
                        if (receiptBuckets[r].Date > issueBuckets[i].Date) continue;

                        if (receiptBuckets[r].RemainingQty <= currentIssueRemaining)
                        {
                            currentIssueRemaining -= receiptBuckets[r].RemainingQty;
                            receiptBuckets[r] = (receiptBuckets[r].Trans, 0, receiptBuckets[r].Date);
                        }
                        else
                        {
                            receiptBuckets[r] = (receiptBuckets[r].Trans, receiptBuckets[r].RemainingQty - currentIssueRemaining, receiptBuckets[r].Date);
                            currentIssueRemaining = 0;
                        }
                    }

                    issueBuckets[i] = (issueBuckets[i].Trans, currentIssueRemaining, issueBuckets[i].Date);
                }

                var survivingReceipts = receiptBuckets.Where(r => r.RemainingQty > 0.0001).ToList();

                if (survivingReceipts.Count == 0)
                {
                    AppendLog("All packages consumed by ledger replay. In-stock is 0.", Color.Yellow);
                    return;
                }

                // =========================================================================
                // API CALL 2: Fetch Metadata (PACKCODE, BOOKNUM, UDATE) ONLY for survivors
                // =========================================================================
                var survivingDocNos = survivingReceipts
                    .Select(x => x.Trans.LOGDOCNO.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var docData = new Dictionary<string, (string BookNum, string UDate, Dictionary<double, string> Packs)>(StringComparer.OrdinalIgnoreCase);

                const int batchSize = 30;
                for (int i = 0; i < survivingDocNos.Count; i += batchSize)
                {
                    var batch = survivingDocNos.Skip(i).Take(batchSize).ToList();
                    string docFilter = string.Join(" or ", batch.Select(d => $"DOCNO eq '{Uri.EscapeDataString(d)}'"));
                    string batchDocUrl = $"{baseUrl}/DOCUMENTS_P?$filter=({docFilter})" +
                                         $"&$select=DOCNO,BOOKNUM,UDATE,TOWARHSNAME" +
                                         $"&$expand=TRANSORDER_P_SUBFORM($filter=PARTNAME eq '{Uri.EscapeDataString(partName)}';$select=PARTNAME,TQUANT,PACKCODE,WARHSNAME)";

                    string docResponseBody = await ExecuteWithPooledClientAsync(async client =>
                    {
                        using var response = await client.GetAsync(batchDocUrl);
                        if (!response.IsSuccessStatusCode) return null;
                        return await response.Content.ReadAsStringAsync();
                    });

                    if (!string.IsNullOrEmpty(docResponseBody))
                    {
                        var docApiResponse = JsonConvert.DeserializeObject<JObject>(docResponseBody);
                        var docs = docApiResponse?["value"] as JArray;

                        if (docs != null)
                        {
                            foreach (var doc in docs)
                            {
                                string docNo = doc["DOCNO"]?.ToString();
                                string bookNum = doc["BOOKNUM"]?.ToString() ?? "";
                                string uDate = doc["UDATE"]?.ToString() ?? "";

                                var packMap = new Dictionary<double, string>();
                                if (doc["TRANSORDER_P_SUBFORM"] is JArray transP)
                                {
                                    foreach (var line in transP)
                                    {
                                        double q = line["TQUANT"] != null ? (double)line["TQUANT"] : 0;
                                        string pCode = line["PACKCODE"]?.ToString() ?? "";
                                        packMap[q] = pCode;
                                    }
                                }

                                docData[docNo] = (bookNum, uDate, packMap);
                            }
                        }
                    }
                }

                // =========================================================================
                // STEP 3: Populate dgvINSTOCKONLY with surviving physical stock & accurate time
                // =========================================================================
                dgvINSTOCKONLY.SuspendLayout();
                try
                {
                    foreach (var item in survivingReceipts)
                    {
                        string docNo = item.Trans.LOGDOCNO.Trim();
                        string bookNum = item.Trans.BOOKNUM ?? "";
                        string packCode = "";

                        // Prioritize the enriched UDATE from DOCUMENTS_P because it holds the true hour/minute
                        string displayDate = "";
                        if (docData.TryGetValue(docNo, out var meta))
                        {
                            if (!string.IsNullOrWhiteSpace(meta.BookNum))
                            {
                                bookNum = meta.BookNum;
                            }

                            if (!string.IsNullOrWhiteSpace(meta.UDate))
                            {
                                displayDate = FormatPriorityDate(meta.UDate);
                            }

                            var matchedPack = meta.Packs.FirstOrDefault(kvp => Math.Abs(kvp.Key - item.Trans.TQUANT) < 0.0001);
                            if (!string.IsNullOrEmpty(matchedPack.Value))
                            {
                                packCode = matchedPack.Value;
                            }
                            else if (meta.Packs.Count > 0)
                            {
                                packCode = meta.Packs.Values.First();
                            }
                        }

                        // Fallback to trans.CURDATE only if DOCUMENTS_P didn't return a date
                        if (string.IsNullOrWhiteSpace(displayDate))
                        {
                            displayDate = FormatPriorityDate(item.Trans.CURDATE);
                        }

                        dgvINSTOCKONLY.Rows.Add(
                            displayDate,
                            item.Trans.LOGDOCNO,
                            item.Trans.DOCDES,
                            item.Trans.SUPCUSTNAME,
                            bookNum,
                            item.RemainingQty,
                            packCode
                        );
                    }
                }
                finally
                {
                    dgvINSTOCKONLY.ResumeLayout();
                }

                ColorTheRows2(dgvINSTOCKONLY);
            }
            catch (HttpRequestException ex)
            {
                AppendLog($"Request error: {ex.Message}", Color.Red);
            }
            catch (Exception ex)
            {
                AppendLog($"Stock movement error: {ex.Message}", Color.Red);
            }
        }






        private void InitializeInStockGrid()
        {
            dgvINSTOCKONLY.AutoGenerateColumns = false;
            dgvINSTOCKONLY.Columns.Clear();
            dgvINSTOCKONLY.Columns.AddRange(new DataGridViewColumn[]
            {
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "UDATE",
            HeaderText = "Transaction Date",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "UDATE"
        },
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "LOGDOCNO",
            HeaderText = "Document Number",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "LOGDOCNO"
        },
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "DOCDES",
            HeaderText = "DOCDES",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "DOCDES"
        },
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "SUPCUSTNAME",
            HeaderText = "Source_Requester",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "SUPCUSTNAME"
        },
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "BOOKNUM",
            HeaderText = "Client`s Document",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "BOOKNUM"
        },
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "TQUANT",
            HeaderText = "QTY",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "TQUANT"
        },
        new DataGridViewTextBoxColumn
        {
            DataPropertyName = "PACKNAME",
            HeaderText = "PACK",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
            Name = "PACKNAME"
        }
            });

            dgvINSTOCKONLY.Rows.Clear();
        }



















        private void ColorTheRows(DataGridView dataGridView)
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.OwningColumn.Name == "BALANCE")
                    {
                        if (int.TryParse(cell.Value?.ToString(), out int balanceValue))
                        {
                            if (balanceValue > 0)
                            {
                                cell.Style.BackColor = Color.LightGreen;
                                cell.Style.ForeColor = Color.Black;
                            }
                            else
                            {
                                cell.Style.BackColor = Color.IndianRed;
                            }
                        }
                    }
                    else if (cell.OwningColumn.Name == "TQUANT")
                    {
                        var docDesCell = row.Cells["DOCDES"];
                        if (docDesCell != null && docDesCell.Value != null)
                        {
                            string docDesValue = docDesCell.Value.ToString();
                            if (docDesValue.Contains("קבלות"))
                            {
                                cell.Style.BackColor = Color.LightGreen;
                                cell.Style.ForeColor = Color.Black;
                            }
                            else if (docDesValue.Contains("נפוק"))
                            {
                                cell.Style.BackColor = Color.IndianRed;
                            }
                            else if (docDesValue.Contains("ללקוח"))
                            {
                                cell.Style.BackColor = Color.BlueViolet;
                            }
                            else if (docDesValue.Contains("העברה"))
                            {
                                cell.Style.BackColor = Color.IndianRed;
                            }
                        }
                    }
                }
            }
        }

        private void ColorTheRows2(DataGridView dataGridView)
        {
            // 1. Convert rows to a list for easier processing/sorting
            var allRows = dataGridView.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow && r.Cells["DOCDES"].Value?.ToString() != "קיזוז אוטומטי")
                .ToList();

            // 2. Identify the first IC (Inventory Count) date to use as a baseline
            DateTime? icDate = null;
            var sortedByDate = allRows
                .OrderBy(row => DateTime.TryParse(row.Cells["UDATE"].Value?.ToString(), out var d) ? d : DateTime.MinValue)
                .ToList();

            foreach (var row in sortedByDate)
            {
                string docNo = row.Cells["LOGDOCNO"].Value?.ToString() ?? "";
                if (docNo.StartsWith("IC"))
                {
                    icDate = DateTime.TryParse(row.Cells["UDATE"].Value?.ToString(), out var d) ? d : DateTime.MinValue;
                    break;
                }
            }

            // 3. Track which rows are "Actual Stock"
            HashSet<DataGridViewRow> actualStockRows = new HashSet<DataGridViewRow>();
            HashSet<DataGridViewRow> matchedOutRows = new HashSet<DataGridViewRow>();

            // Process only rows from the IC date forward
            var relevantRows = icDate.HasValue
                ? sortedByDate.Where(r => DateTime.TryParse(r.Cells["UDATE"].Value?.ToString(), out var d) && d >= icDate.Value).ToList()
                : sortedByDate;

            foreach (var row in relevantRows)
            {
                string docNo = row.Cells["LOGDOCNO"].Value?.ToString() ?? "";
                if (docNo.StartsWith("GR") && int.TryParse(row.Cells["TQUANT"].Value?.ToString(), out int qty) && qty > 0)
                {
                    bool hasOutgoing = false;
                    foreach (var potentialMatch in relevantRows)
                    {
                        if (matchedOutRows.Contains(potentialMatch) || potentialMatch == row) continue;

                        string pDocNo = potentialMatch.Cells["LOGDOCNO"].Value?.ToString() ?? "";
                        int.TryParse(potentialMatch.Cells["TQUANT"].Value?.ToString(), out int pQty);

                        // Matching logic: Outgoing types or IC balancing
                        bool isOutgoingType = pDocNo.StartsWith("ROB") ||
                                             pDocNo.StartsWith("SH") || pDocNo.StartsWith("WR") || pDocNo.StartsWith("IC");  //pDocNo.StartsWith("RD") ||

                        if (isOutgoingType && Math.Abs(pQty) == Math.Abs(qty))
                        {
                            hasOutgoing = true;
                            matchedOutRows.Add(potentialMatch);
                            break;
                        }
                    }

                    if (!hasOutgoing)
                    {
                        actualStockRows.Add(row);
                    }
                }
            }

            // 4. Apply Colors
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow) continue;

                var tQuantCell = row.Cells["TQUANT"];
                var docDesValue = row.Cells["DOCDES"].Value?.ToString() ?? "";

                // Default Reset
                tQuantCell.Style.BackColor = dataGridView.DefaultCellStyle.BackColor;
                tQuantCell.Style.ForeColor = dataGridView.DefaultCellStyle.ForeColor;

                // Apply "Actual In Stock" Highlight (Dark Green / White Font)
                if (actualStockRows.Contains(row))
                {
                    tQuantCell.Style.BackColor = Color.DarkGreen;
                    tQuantCell.Style.ForeColor = Color.White;
                    tQuantCell.Style.Font = new System.Drawing.Font(dataGridView.Font, FontStyle.Bold);
                }
                else
                {
                    // Fallback to your existing logic for other movements
                    if (docDesValue.Contains("קבלות"))
                    {
                        tQuantCell.Style.BackColor = Color.LightGreen;
                        tQuantCell.Style.ForeColor = Color.Black;
                    }
                    else if (docDesValue.Contains("נפוק") || docDesValue.Contains("העברה"))
                    {
                        tQuantCell.Style.BackColor = Color.IndianRed;
                        tQuantCell.Style.ForeColor = Color.White;
                    }
                    else if (docDesValue.Contains("ללקוח"))
                    {
                        tQuantCell.Style.BackColor = Color.BlueViolet;
                        tQuantCell.Style.ForeColor = Color.White;
                    }
                }
            }
        }
        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the row index is valid
            {
                // Get the selected row from dataGridView2
                var selectedRow2 = dataGridView2.Rows[e.RowIndex];
                // Get the selected row from dataGridView1
                var selectedRow1 = dataGridView1.CurrentRow;
                if (selectedRow1 != null)
                {
                    // Extract values from the selected row's cells in dataGridView1
                    string partName = selectedRow1.Cells["PARTNAME"].Value.ToString();
                    string mfpn = selectedRow1.Cells["MNFPARTNAME"].Value.ToString();
                    string partDes = selectedRow1.Cells["PARTDES"].Value.ToString();
                    // Extract the balance value from the selected row's cell in dataGridView2
                    int balance = int.Parse(selectedRow2.Cells["TQUANT"].Value.ToString());
                    // Create a PR_PART object with the extracted data
                    PR_PART part = new PR_PART
                    {
                        PARTNAME = partName,
                        MNFPARTNAME = mfpn,
                        PARTDES = partDes,
                        QTY = balance
                    };
                    string originalDtime = selectedRow2.Cells["UDATE"].Value?.ToString();

                    // Use IsNullOrWhiteSpace to catch null, "", and " "
                    if (!string.IsNullOrWhiteSpace(originalDtime))
                    {
                        printStickerDuplicate(part, originalDtime);
                        //MessageBox.Show(originalDtime);
                    }
                    else
                    {
                        MessageBox.Show("Wait for the DATE to load");
                    }

                }
            }
        }
        private void InitializeContextMenu()
        {
            contextMenuStrip = new ContextMenuStrip();
            foreach (var item in cmbPackCode.Items)
            {
                contextMenuStrip.Items.Add(item.ToString(), null, ContextMenuItem_Click);
                //AppendLog($"Added context menu item: {item}\n");
            }
        }
        private async void ContextMenuItem_Click(object sender, EventArgs e)
        {
            AppendLog("Context menu item clicked\n");
            if (sender is ToolStripMenuItem menuItem && contextMenuStrip.Tag is DataGridViewRow selectedRow)
            {
                //AppendLog("Context menu item is ToolStripMenuItem\n");
                string selectedPackCode = menuItem.Text;
                string docNo = selectedRow.Cells["LOGDOCNO"].Value.ToString();
                // Extract PARTNAME from groupBox4.Text
                string partName = groupBox4.Text.Replace("Stock Movements for ", "").Trim();
                // Confirm the update
                DialogResult result = MessageBox.Show($"Do you want to update the package to '{selectedPackCode}' for part '{partName}'?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Set the color to green
                    AppendLog($"Only through web interface! ☹️\n", Color.Red);

                }
            }
        }
        private string statusUrl { get; set; }
        private async Task UpdatePackage(string docNo, string docType, string partName, string packCode)
        {
            string url = $"{baseUrl}/DOCUMENTS_P?$filter=DOCNO eq '{docNo}' and TYPE eq '{docType}'&$expand=TRANSORDER_P_SUBFORM($filter=PARTNAME eq '{partName}')";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Set the request headers
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.ApiUsername}:{settings.ApiPassword}"));
                    string credentials = SelectTheCredentialsByLoggedUser(settings);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                    // Make the HTTP GET request
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    if (apiResponse == null)
                    {
                        AppendLog("apiResponse is null\n");
                        return;
                    }
                    var document = apiResponse["value"]?.FirstOrDefault();
                    if (document == null)
                    {
                        AppendLog("No document found in apiResponse\n");
                        return;
                    }
                    var transOrderToken = document["TRANSORDER_P_SUBFORM"];
                    if (transOrderToken == null)
                    {
                        AppendLog("document['TRANSORDER_P_SUBFORM'] is null\n");
                        return;
                    }
                    var transOrder = transOrderToken.FirstOrDefault();
                    if (transOrder == null)
                    {
                        AppendLog("No transOrder found in document['TRANSORDER_P_SUBFORM']\n");
                        return;
                    }
                    string kline = transOrder["KLINE"].ToString();
                    string type = transOrder["TYPE"].ToString();
                    string trans = transOrder["TRANS"].ToString();
                    string transOrderUrl = $"{baseUrl}/DOCUMENTS_P(DOCNO='{docNo}',TYPE='{docType}')/TRANSORDER_P_SUBFORM(KLINE={kline},TYPE='{type}',TRANS={trans})";
                    AppendLog($"PATCH URL: {transOrderUrl}\n"); // Log the PATCH URL
                    // Check if the document is finalized
                    string originalStatus = document["STATDES"]?.ToString();
                    if (originalStatus == "סופית")
                    {
                        // Update the document status to allow modifications
                        var updateStatusPayload = new { STATDES = "טיוטא" };
                        string statusPayload = JsonConvert.SerializeObject(updateStatusPayload);
                        var statusContent = new StringContent(statusPayload, Encoding.UTF8, "application/json");
                        string statusUrl = $"{baseUrl}/DOCUMENTS_P(DOCNO='{docNo}',TYPE='{docType}')";
                        HttpResponseMessage statusResponse = await client.PatchAsync(statusUrl, statusContent);
                        if (!statusResponse.IsSuccessStatusCode)
                        {
                            string errorContent = await statusResponse.Content.ReadAsStringAsync();
                            AppendLog($"Error updating document status: {statusResponse.StatusCode}\n{errorContent}\n");
                            return;
                        }
                    }
                    var updatePayload = new { PACKCODE = packCode };
                    string jsonPayload = JsonConvert.SerializeObject(updatePayload);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    // Make the HTTP PATCH request
                    HttpResponseMessage patchResponse = await client.PatchAsync(transOrderUrl, content);
                    if (patchResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Package updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        selectedRowForContextMenu.Cells["PACKNAME"].Value = packCode; // Update the DataGridView cell
                        // Revert the document status back to its original state if it was finalized
                        if (originalStatus == "סופית")
                        {
                            var revertStatusPayload = new { STATDES = originalStatus };
                            string revertPayload = JsonConvert.SerializeObject(revertStatusPayload);
                            var revertContent = new StringContent(revertPayload, Encoding.UTF8, "application/json");
                            HttpResponseMessage revertResponse = await client.PatchAsync(statusUrl, revertContent);
                            if (!revertResponse.IsSuccessStatusCode)
                            {
                                string errorContent = await revertResponse.Content.ReadAsStringAsync();
                                AppendLog($"Error reverting document status: {revertResponse.StatusCode}\n{errorContent}\n");
                            }
                        }
                    }
                    else
                    {
                        string errorContent = await patchResponse.Content.ReadAsStringAsync();
                        AppendLog($"Error updating package: {patchResponse.StatusCode}\n{errorContent}\n");
                    }
                }
                catch (HttpRequestException ex)
                {
                    AppendLog($"Request error: {ex.Message}\n", Color.Red);
                }
                catch (Exception ex)
                {
                    AppendLog($"An error occurred: {ex.Message}\n");
                }
            }
        }
        private async void dataGridView2_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0) // Ensure the row and column indices are valid and right mouse button is clicked
            {
                var selectedRow = dataGridView2.Rows[e.RowIndex];
                var clickedCell = selectedRow.Cells[e.ColumnIndex];
                // Check if the clicked cell is in the DOCDES column
                if (clickedCell.OwningColumn.Name == "DOCDES")
                {
                    var docDesCell = clickedCell;
                    var serialNameCell = selectedRow.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.OwningColumn.Name == "LOGDOCNO");
                    if (docDesCell != null && docDesCell.Value != null && docDesCell.Value.ToString().Contains("נפוק"))
                    {
                        if (serialNameCell != null && serialNameCell.Value != null)
                        {
                            string serialName = serialNameCell.Value.ToString();
                            //MessageBox.Show(serialName);
                            ShowSerialDetails(serialName);
                        }
                    }
                }
                // Check if the clicked cell is in the PACK column
                else if (clickedCell.OwningColumn.Name == "PACKNAME")
                {
                    //AppendLog($"Right-clicked on PACK cell\n");
                    contextMenuStrip.Tag = selectedRow; // Store the selected row in the context menu's Tag property
                    contextMenuStrip.Show(Cursor.Position);
                }
            }
            await Task.Delay(10); // Optional delay to allow the context menu to show
        }

        private async void ShowSerialDetails(string serialName)
        {
            string url = $"{baseUrl}/SERIAL?$filter=SERIALNAME eq '{serialName}'&$select=PARTNAME,PARTDES,SERIALNAME,REVNAME,REVNUM,SERIALSTATUSDES,OWNERLOGIN,ORDNAME,QUANT";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));



                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");


                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    var serialDetails = apiResponse["value"].FirstOrDefault();
                    if (serialDetails != null)
                    {
                        Form popupForm = new Form
                        {
                            Text = $"{serialName} Details",
                            Size = new Size(500, 300),
                            StartPosition = FormStartPosition.CenterScreen,
                            BackColor = Color.FromArgb(50, 50, 50),
                            ForeColor = Color.FromArgb(220, 220, 220)
                        };
                        DataGridView dataGridView = new DataGridView
                        {
                            Dock = DockStyle.Fill,
                            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                            BackgroundColor = Color.FromArgb(50, 50, 50),
                            ForeColor = Color.FromArgb(220, 220, 220),
                            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                            {
                                BackColor = Color.FromArgb(50, 50, 50),
                                ForeColor = Color.FromArgb(220, 220, 220)
                            },
                            DefaultCellStyle = new DataGridViewCellStyle
                            {
                                BackColor = Color.FromArgb(50, 50, 50),
                                ForeColor = Color.FromArgb(220, 220, 220)
                            },
                            EnableHeadersVisualStyles = false,
                            RowHeadersVisible = false,
                            ColumnCount = 2,
                            AllowUserToAddRows = false,
                            AllowUserToDeleteRows = false,
                            ReadOnly = true
                        };
                        dataGridView.Columns[0].Name = "Field";
                        dataGridView.Columns[1].Name = "Value";
                        dataGridView.Rows.Add("PARTNAME", serialDetails["PARTNAME"]?.ToString());
                        dataGridView.Rows.Add("PARTDES", serialDetails["PARTDES"]?.ToString());
                        dataGridView.Rows.Add("SERIALNAME", serialDetails["SERIALNAME"]?.ToString());
                        dataGridView.Rows.Add("REVNAME", serialDetails["REVNAME"]?.ToString());
                        dataGridView.Rows.Add("REVNUM", serialDetails["REVNUM"]?.ToString());
                        dataGridView.Rows.Add("SERIALSTATUSDES", serialDetails["SERIALSTATUSDES"]?.ToString());
                        dataGridView.Rows.Add("OWNERLOGIN", serialDetails["OWNERLOGIN"]?.ToString());
                        dataGridView.Rows.Add("ORDNAME", serialDetails["ORDNAME"]?.ToString());
                        dataGridView.Rows.Add("QUANT", serialDetails["QUANT"]?.ToString());
                        popupForm.Controls.Add(dataGridView);
                        popupForm.Show();
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Request error ShowSerialDetails: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred ShowSerialDetails: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private async void btnINSERTlogpart_Click(object sender, EventArgs e)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();

                string partName = txtbIPN.Text.Trim();
                string partDes = txtbDESC.Text.Trim();
                string partMFPN = txtbMFPN.Text.Trim().ToUpper();
                string partMNFDes = txtbMNF.Text.Trim().ToUpper();

                await InsertOrUpdateLogPartAsync(partName, partDes, partMFPN, partMNFDes);

                stopwatch.Stop();
                UpdatePing(stopwatch.ElapsedMilliseconds);
                btnClear.PerformClick();
            }
            catch (Exception ex)
            {
                AppendLog($"Error: {ex.Message}", Color.Red);
            }
        }


        private async Task InsertOrUpdateLogPartAsync(string partName, string partDes, string partMFPN, string partMNFDes)
        {
            if (string.IsNullOrWhiteSpace(partName) || string.IsNullOrWhiteSpace(partDes) ||
                string.IsNullOrWhiteSpace(partMFPN) || string.IsNullOrWhiteSpace(partMNFDes))
            {
                throw new ArgumentException("All fields must be filled.");
            }

            // Truncate to DB limits
            if (partMNFDes.Length > 32)
                partMNFDes = partMNFDes.Substring(0, 32).Replace("&", "n");

            string partMNFName = partMNFDes.Length > 10 ? partMNFDes.Substring(0, 10) : partMNFDes;

            int existingPartId = await CheckIfIPNExists(partName);

            if (existingPartId > 0)
            {
                await AddingAltMFPNtoIPN(existingPartId, partMFPN, partDes, partMNFName, partMNFDes);
                //await DisplayInsertedData(existingPartId);
                //AppendLog(partName + " already exists, added new MFPN under existing IPN.\n", Color.Yellow);
            }
            else
            {
                int partId = await InsertLogPart(partName, partDes);
                int mnfId = await GetOrInsertManufacturer(partMNFName, partMNFDes);
                await InsertPartMnfOne(partId, partMFPN, mnfId, partDes);
                //await DisplayInsertedData(partId);
                //AppendLog(partName + " and its MFPN added successfully.\n", Color.LightGreen);
            }
        }






        //private async Task AddingAltMFPNtoIPN(int partId, string partMFPN, string partDes, string mnfName, string mnfDes)
        //{
        //    try
        //    {
        //        using (HttpClient client = new HttpClient())
        //        {
        //            client.DefaultRequestHeaders.Accept.Clear();
        //            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //            // Authenticate client
        //            string usedUser = ApiHelper.AuthenticateClient(client);

        //            // --- Step 1: Check if this MFPN already exists for the IPN ---
        //            string checkUrl = $"{baseUrl}/PARTMNFONE?$filter=PART eq {partId} and MNFPARTNAME eq '{Uri.UnescapeDataString(partMFPN)}'";
        //            HttpResponseMessage checkResponse = await client.GetAsync(checkUrl);
        //            checkResponse.EnsureSuccessStatusCode();
        //            string checkContent = await checkResponse.Content.ReadAsStringAsync();
        //            var checkData = JsonConvert.DeserializeObject<JObject>(checkContent);

        //            // Updated check: OData returns "value" array
        //            bool mfpnExists = checkData["value"]?.Any() == true;
        //            if (mfpnExists)
        //            {
        //                AppendLog($"ℹ️ MFPN '{partMFPN}' already exists for PART ID {partId}. Skipping insert.", Color.Yellow);
        //                return;
        //            }

        //            // --- Step 2: Ensure the manufacturer name is unique for this IPN ---
        //            string uniqueMnfName = await GetUnusedManufacturerName(partId, mnfName);

        //            // Check or insert manufacturer
        //            int mnfId = await GetOrInsertManufacturer(uniqueMnfName, mnfDes);

        //            // --- Step 3: Construct payload and POST ---
        //            var newPartMnfSubformItem = new
        //            {
        //                PART = partId,
        //                MNFPARTNAME = partMFPN,
        //                MNFPARTDES = partDes,
        //                MNFNAME = uniqueMnfName,
        //                MNFDES = mnfDes
        //            };

        //            string url = $"{baseUrl}/PARTMNFONE";
        //            string jsonPayload = JsonConvert.SerializeObject(newPartMnfSubformItem);
        //            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        //            HttpResponseMessage response = await client.PostAsync(url, content);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                AppendLog($"✅ MFPN '{partMFPN}' added successfully for PART ID {partId}.", Color.Green);
        //                addedNewMFPNaltsCount++;
        //            }
        //            else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        //            {
        //                AppendLog($"⚠️ Manufacturer name must be unique for this IPN. Conflict inserting '{uniqueMnfName}'.", Color.Orange);
        //            }
        //            else
        //            {
        //                string errorContent = await response.Content.ReadAsStringAsync();
        //                throw new HttpRequestException($"Error adding new MFPN: {response.StatusCode}\n{errorContent}");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendLog($"❌ Error adding MFPN '{partMFPN}' for PART ID {partId}: {ex.Message}", Color.Red);
        //    }
        //}

        private async Task AddingAltMFPNtoIPN(int partId, string partMFPN, string partDes, string mnfName, string mnfDes)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // Authenticate client
                    string usedUser = ApiHelper.AuthenticateClient(client);

                    // --- Step 1: Check if this MFPN already exists for the IPN ---
                    // 1. First escape OData single quotes by doubling them up (' -> '')
                    string oDataSafeMFPN = partMFPN.Replace("'", "''");
                    // 2. Then URL encode characters like '#' or '&' so they pass through the URI fragment parser
                    string escapedMFPN = Uri.EscapeDataString(oDataSafeMFPN);

                    string checkUrl = $"{baseUrl}/PARTMNFONE?$filter=PART eq {partId} and MNFPARTNAME eq '{escapedMFPN}'";
                    HttpResponseMessage checkResponse = await client.GetAsync(checkUrl);
                    checkResponse.EnsureSuccessStatusCode();
                    string checkContent = await checkResponse.Content.ReadAsStringAsync();
                    var checkData = JsonConvert.DeserializeObject<JObject>(checkContent);

                    // Updated check: OData returns "value" array
                    bool mfpnExists = checkData["value"]?.Any() == true;
                    if (mfpnExists)
                    {
                        AppendLog($"ℹ️ MFPN '{partMFPN}' already exists for PART ID {partId}. Skipping insert.", Color.Yellow);
                        return;
                    }

                    // --- Step 2: Ensure the manufacturer name is unique for this IPN ---
                    string uniqueMnfName = await GetUnusedManufacturerName(partId, mnfName);

                    // Check or insert manufacturer
                    int mnfId = await GetOrInsertManufacturer(uniqueMnfName, mnfDes);

                    // --- Step 3: Construct payload and POST ---
                    // Note: Raw JSON handling does not require OData character escaping
                    var newPartMnfSubformItem = new
                    {
                        PART = partId,
                        MNFPARTNAME = partMFPN,
                        MNFPARTDES = partDes,
                        MNFNAME = uniqueMnfName,
                        MNFDES = mnfDes
                    };

                    string url = $"{baseUrl}/PARTMNFONE";
                    string jsonPayload = JsonConvert.SerializeObject(newPartMnfSubformItem);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        AppendLog($"✅ MFPN '{partMFPN}' added successfully for PART ID {partId}.", Color.Green);
                        addedNewMFPNaltsCount++;
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    {
                        AppendLog($"⚠️ Manufacturer name must be unique for this IPN. Conflict inserting '{uniqueMnfName}'.", Color.Orange);
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        throw new HttpRequestException($"Error adding new MFPN: {response.StatusCode}\n{errorContent}");
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog($"❌ Error adding MFPN '{partMFPN}' for PART ID {partId}: {ex.Message}", Color.Red);
            }
        }

        private async Task<string> GetUnusedManufacturerName(int partId, string baseMnfName)
        {
            string url = $"{baseUrl}/PART?$filter=PART eq {partId}&$expand=PARTMNF_SUBFORM";
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));



                string usedUser = ApiHelper.AuthenticateClient(client);
                //AppendLog($"User used: {usedUser}\n");


                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                var part = apiResponse["value"]?.FirstOrDefault();
                if (part != null)
                {
                    var usedMnfNames = part["PARTMNF_SUBFORM"]?
                        .Select(m => m["MNFNAME"]?.ToString())
                        .Where(name => !string.IsNullOrEmpty(name))
                        .ToHashSet();
                    // Generate a unique manufacturer name
                    string uniqueMnfName = baseMnfName;
                    int counter = 1;
                    while (usedMnfNames != null && usedMnfNames.Contains(uniqueMnfName))
                    {
                        uniqueMnfName = $"{baseMnfName}{counter}";
                        counter++;
                    }
                    return uniqueMnfName;
                }
                // If no PARTMNF_SUBFORM is found, return the base name
                return baseMnfName;
            }
        }
        private async Task AddToPartMnfSubform(int partId, string partMFPN, string partDes, string mnfName, string mnfDes)
        {
            // Ensure the manufacturer name is unique
            string uniqueMnfName = await GetUniqueManufacturerName(mnfName);
            // Check if the manufacturer exists, if not, create it
            int mnfId = await EnsureManufacturerExists(uniqueMnfName, mnfDes);
            // Construct the payload for the new PARTMNF_SUBFORM item
            var newPartMnfSubformItem = new
            {
                PART = partId,
                MNFPARTNAME = partMFPN,
                MNFPARTDES = partDes,
                MNF = mnfId // Use the manufacturer ID
            };
            // Construct the URL for the PARTMNFONE endpoint
            string url = $"{baseUrl}/PARTMNFONE";
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.ApiUsername}:{settings.ApiPassword}"));
                string credentials = SelectTheCredentialsByLoggedUser(settings);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                // Serialize the payload to JSON
                string jsonPayload = JsonConvert.SerializeObject(newPartMnfSubformItem);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                // Send the POST request
                HttpResponseMessage response = await client.PostAsync(url, content);
                // Handle the response
                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Error adding to PARTMNF_SUBFORM: {response.StatusCode}\n{errorContent}");
                }
            }
        }
        private async Task<string> GetUniqueManufacturerName(string baseMnfName)
        {
            string uniqueMnfName = baseMnfName;
            int counter = 1;
            while (true)
            {
                // Check if the manufacturer exists
                string url = $"{baseUrl}/MNFCTR?$filter=MNFNAME eq '{Uri.EscapeDataString(uniqueMnfName)}'";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));



                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");

                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    // If no manufacturer is found, return the unique name
                    if (!apiResponse["value"].Any())
                    {
                        return uniqueMnfName;
                    }
                }
                // If the manufacturer exists, append a number and try again
                uniqueMnfName = $"{baseMnfName}{counter}";
                counter++;
            }
        }
        private async Task<int> EnsureManufacturerExists(string mnfName, string mnfDes)
        {
            // Check if the manufacturer exists
            string url = $"{baseUrl}/MNFCTR?$filter=MNFNAME eq '{Uri.EscapeDataString(mnfName)}'";
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                string usedUser = ApiHelper.AuthenticateClient(client);
                //AppendLog($"User used: {usedUser}\n");


                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                var manufacturer = apiResponse["value"].FirstOrDefault();
                if (manufacturer != null)
                {
                    // Return the existing manufacturer ID
                    return manufacturer["MNF"].Value<int>();
                }
            }
            // If the manufacturer does not exist, create it
            var mnfData = new
            {
                MNFNAME = mnfName,
                MNFDES = mnfDes
            };
            string insertUrl = $"{baseUrl}/MNFCTR";
            using (HttpClient client = new HttpClient())
            {
                string jsonMnfData = JsonConvert.SerializeObject(mnfData);
                var content = new StringContent(jsonMnfData, Encoding.UTF8, "application/json");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                string usedUser = ApiHelper.AuthenticateClient(client);
                //AppendLog($"User used: {usedUser}\n");


                HttpResponseMessage response = await client.PostAsync(insertUrl, content);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var responseData = JsonConvert.DeserializeObject<JObject>(responseBody);
                // Return the newly created manufacturer ID
                return responseData["MNF"].Value<int>();
            }
        }
        private async Task<int> CheckIfIPNExists(string partName)
        {
            string url = $"{baseUrl}/LOGPART?$filter=PARTNAME eq '{partName}'";
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                string usedUser = ApiHelper.AuthenticateClient(client);
                //AppendLog($"User used: {usedUser}\n");


                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);

                var part = apiResponse["value"]?.FirstOrDefault();
                if (part?["PART"] != null)
                {
                    return part["PART"].Value<int>();
                }
                return 0;
            }
        }
        private async Task<bool> CheckIfMFPNIsDifferent(int partId, string partMFPN)
        {
            string url = $"{baseUrl}/PARTMNFONE?$filter=PART eq {partId}";
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.ApiUsername}:{settings.ApiPassword}"));
                string credentials = SelectTheCredentialsByLoggedUser(settings);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                var mfpn = apiResponse["value"].FirstOrDefault(p => p["MNFPARTNAME"].ToString() == partMFPN);
                return mfpn == null;
            }
        }
        private async Task<int?> GetManufacturerId(int partid, string partMFPN)
        {
            // Construct the URL to query the PART entity and expand the PARTMNF_SUBFORM
            string url = $"{baseUrl}/PART?$filter=PART eq '{partid}'&$expand=PARTMNF_SUBFORM";
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.ApiUsername}:{settings.ApiPassword}"));
                string credentials = SelectTheCredentialsByLoggedUser(settings);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                // Send the GET request
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                // Parse the JSON response
                var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                var part = apiResponse["value"]?.FirstOrDefault();
                if (part != null)
                {
                    // Look for the matching MFPN in the PARTMNF_SUBFORM
                    var manufacturer = part["PARTMNF_SUBFORM"]?
                        .FirstOrDefault(m => m["MNFPARTNAME"]?.ToString() == partMFPN);
                    if (manufacturer != null)
                    {
                        // Return the MNF (manufacturer ID)
                        return manufacturer["MNF"]?.Value<int>();
                    }
                }
                // Return null if no matching manufacturer is found
                return null;
            }
        }


        private async Task<int> InsertLogPart(string partName, string partDes)
        {
            var logPartData = new
            {
                PARTNAME = partName,
                PARTDES = partDes,
                TYPE = "R"
            };

            string url = $"{baseUrl}/LOGPART";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    //string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{settings.ApiUsername}:{settings.ApiPassword}"));
                    string credentials = SelectTheCredentialsByLoggedUser(settings);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                    string jsonLogPartData = JsonConvert.SerializeObject(logPartData);
                    var content = new StringContent(jsonLogPartData, Encoding.UTF8, "application/json");




                    AppendLog("📡 Sending request to insert LOGPART...", System.Drawing.Color.Yellow);
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();
                    var responseData = JsonConvert.DeserializeObject<JObject>(responseBody);

                    int? partId = responseData["PART"]?.Value<int>();
                    if (partId.HasValue)
                    {
                        AppendLog($"✅ Insert successful. New PART ID: {partId.Value}", System.Drawing.Color.LimeGreen);
                        insertedRowsCount++;
                        return partId.Value;
                    }
                    else
                    {
                        AppendLog($"❌ Insert succeeded, but PART ID missing in response: {responseBody}", System.Drawing.Color.Red);
                        return -2; // Specific failure: PART not found
                    }
                }
                catch (HttpRequestException ex)
                {
                    AppendLog($"❌ HTTP error during insert: {ex.Message}", System.Drawing.Color.Red);
                }
                catch (JsonException ex)
                {
                    AppendLog($"❌ JSON parsing error: {ex.Message}", System.Drawing.Color.Red);
                }
                catch (Exception ex)
                {
                    AppendLog($"❌ Unexpected error: {ex.Message}", System.Drawing.Color.Red);
                }
            }

            return -1; // General failure
        }



        private async Task<int> GetOrInsertManufacturer(string partMNFName, string partMNFDes)
        {
            try
            {
                string url = $"{baseUrl}/MNFCTR?$filter=MNFNAME eq '{Uri.UnescapeDataString(partMNFName)}'";
                using (HttpClient client = new HttpClient())
                {
                    // Set the request headers
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));



                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");

                    // Make the HTTP GET request
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    var manufacturer = apiResponse["value"].FirstOrDefault();
                    if (manufacturer != null)
                    {
                        return manufacturer["MNF"].Value<int>();
                    }
                    else
                    {
                        // Insert the manufacturer if it does not exist
                        var mnfData = new
                        {
                            MNFNAME = partMNFName,
                            MNFDES = partMNFDes
                        };
                        string insertUrl = $"{baseUrl}/MNFCTR";
                        string jsonMnfData = JsonConvert.SerializeObject(mnfData);
                        var content = new StringContent(jsonMnfData, Encoding.UTF8, "application/json");
                        HttpResponseMessage insertResponse = await client.PostAsync(insertUrl, content);
                        insertResponse.EnsureSuccessStatusCode();
                        // Read the response content
                        string insertResponseBody = await insertResponse.Content.ReadAsStringAsync();
                        var insertResponseData = JsonConvert.DeserializeObject<JObject>(insertResponseBody);
                        return insertResponseData["MNF"].Value<int>(); // Assuming the response contains the generated MNF ID
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog($"GetOrInsertManufacturer error: {ex.Message}", Color.Red);
                return 0;
            }

        }
        private async Task InsertPartMnfOne(int partId, string partMFPN, int mnfId, string partDes)
        {
            var partMnfOneData = new
            {
                PART = partId,
                MNFPARTNAME = partMFPN,
                MNFPARTDES = partDes,
                MNF = mnfId
            };
            string url = $"{baseUrl}/PARTMNFONE";
            using (HttpClient client = new HttpClient())
            {
                // Set the request headers
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                // Set the Authorization header



                string usedUser = ApiHelper.AuthenticateClient(client);
                //AppendLog($"User used: {usedUser}\n");

                // Serialize the partMnfOneData to JSON
                string jsonPartMnfOneData = JsonConvert.SerializeObject(partMnfOneData);
                var content = new StringContent(jsonPartMnfOneData, Encoding.UTF8, "application/json");
                // Make the HTTP POST request
                HttpResponseMessage response = await client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
            }
        }
        private async Task DisplayInsertedData(int partId)
        {
            // string url = $"{baseUrl}/PARTMNFONE?$filter=PART eq {partId}";
            string url = $"{baseUrl}/PARTMNFONE?$filter=PART eq {partId}&$select=PARTNAME,PARTDES,MNFPARTNAME,MNFPARTDES,MNFNAME,MNFDES";
            using (HttpClient client = new HttpClient())
            {
                // Set the request headers
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                // Set the Authorization header



                string usedUser = ApiHelper.AuthenticateClient(client);
                //AppendLog($"User used: {usedUser}\n");

                // Make the HTTP GET request
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                // Read the response content
                string responseBody = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(responseBody);
                // Create a new form to display the data
                if (apiResponse != null)
                {
                    // Calculate the height of the popup window
                    int rowCount = apiResponse.value.Count;
                    int rowHeight = 41; // Height per row
                    int headerHeight = 41; // Height for the header row
                    int calculatedHeight = (rowCount * rowHeight) + headerHeight;
                    // Create a new form to display the data
                    Form popupForm = new Form
                    {
                        Text = "Inserted Data",
                        Size = new Size(1500, Math.Min(calculatedHeight, 600)), // Limit the height to 600 pixels for usability
                        StartPosition = FormStartPosition.CenterScreen,
                        BackColor = Color.FromArgb(60, 60, 60),
                        ForeColor = Color.FromArgb(220, 220, 220),
                        AutoScroll = true // Enable scrolling if the content exceeds the window size
                    };
                    DataGridView dataGridView = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                        BackgroundColor = Color.FromArgb(50, 50, 50),
                        ForeColor = Color.FromArgb(220, 220, 220),
                        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                        {
                            BackColor = Color.FromArgb(50, 50, 50),
                            ForeColor = Color.FromArgb(220, 220, 220)
                        },
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            BackColor = Color.FromArgb(50, 50, 50),
                            ForeColor = Color.FromArgb(220, 220, 220)
                        },
                        EnableHeadersVisualStyles = false,
                        RowHeadersVisible = false,
                        AllowUserToAddRows = false,
                        AllowUserToDeleteRows = false,
                        ReadOnly = true
                    };
                    dataGridView.Columns.Add("PARTNAME", "PARTNAME");
                    dataGridView.Columns.Add("PARTDES", "PARTDES");
                    dataGridView.Columns.Add("MNFPARTNAME", "MNFPARTNAME");
                    dataGridView.Columns.Add("MNFPARTDES", "MNFPARTDES");
                    dataGridView.Columns.Add("MNFNAME", "MNFNAME");
                    dataGridView.Columns.Add("MNFDES", "MNFDES");
                    foreach (var part in apiResponse.value)
                    {
                        dataGridView.Rows.Add(part.PARTNAME, part.PARTDES, part.MNFPARTNAME, part.MNFPARTDES, part.MNFNAME, part.MNFDES);
                    }
                    popupForm.Controls.Add(dataGridView);
                    popupForm.Show();
                }
            }
        }
        private void UpdatePing(long elapsedMilliseconds)
        {
            txtbPing.Text = $"{elapsedMilliseconds} ms";
            if (elapsedMilliseconds < 200)
            {
                txtbPing.BackColor = Color.LightGreen;
                txtbPing.ForeColor = Color.Black;
            }
            else if (elapsedMilliseconds < 500)
            {
                txtbPing.BackColor = Color.Yellow;
                txtbPing.ForeColor = Color.Black;
            }
            else
            {
                txtbPing.BackColor = Color.IndianRed;
                txtbPing.ForeColor = Color.White;
            }
            txtbPing.Update();
        }
        private void txtbBuffer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                // Get the clipboard text
                string clipboardText = Clipboard.GetText();
                // Check if the clipboard text contains tab characters
                if (clipboardText.Contains("\t"))
                {
                    // Split the clipboard text by tab characters
                    string[] values = clipboardText.Split('\t');
                    // Distribute the values across the textboxes
                    if (values.Length > 0) txtbIPN.Text = values[0].Trim();
                    if (values.Length > 1) txtbMNF.Text = values[1].Trim();
                    if (values.Length > 2) txtbMFPN.Text = values[2].Trim();
                    if (values.Length > 3) txtbDESC.Text = values[3].Trim();
                    // Clear the buffer textbox
                    txtbBuffer.Clear();
                    // Prevent the default paste operation
                    e.Handled = true;
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtbIPN.Clear();
            txtbMNF.Clear();
            txtbMFPN.Clear();
            txtbDESC.Clear();
            txtbBuffer.Clear();
        }

        public bool canPrint = false;

        //private async void btnMFG_Click(object sender, EventArgs e)
        //{
        //    canPrint = false;
        //    if (cmbWarehouseList.SelectedItem != null && txtbInputIPN.Text != string.Empty && txtbInputMFPN.Text != string.Empty && txtbPartDescription.Text != string.Empty && txtbManufacturer.Text != string.Empty && int.Parse(txtbInputQty.Text) > 0 && int.Parse(txtbInputQty.Text) <= 50000)
        //    {
        //        string selectedWarehouseName = cmbWarehouseList.SelectedItem.ToString().Split(' ')[0];
        //        var selectedWarehouse = loadedWareHouses.FirstOrDefault(w => w.WARHSNAME == selectedWarehouseName);
        //        if (selectedWarehouse != null)
        //        {
        //            string _BOOKNUM = string.Empty;
        //            string _OWNERLOGIN = ""; //"Yuri_G";
        //            string _SUPNAME = string.Empty;
        //            string _ORDNAME = string.Empty;
        //            int? _OLINE = null;
        //            if (rbtIN.Checked)
        //            {
        //                if (txtbINdoc.Text == string.Empty)
        //                {
        //                    MessageBox.Show("Please enter the supplier document description", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    txtbINdoc.Focus();
        //                    return;
        //                }
        //                else
        //                {
        //                    _BOOKNUM = txtbINdoc.Text;
        //                    _SUPNAME = "CLIENT";
        //                    canPrint = true;
        //                }
        //            }
        //            else if (tbtOUT.Checked)
        //            {
        //                if (txtbOUT.Text == string.Empty)
        //                {
        //                    MessageBox.Show("Please enter the requester", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    txtbOUT.Focus();
        //                    return;
        //                }
        //                else
        //                {
        //                    _BOOKNUM = txtbOUT.Text;
        //                    _SUPNAME = "***";
        //                }
        //            }
        //            else if (rbtMFG.Checked)
        //            {
        //                _BOOKNUM = "MFG";
        //                _SUPNAME = "MFG";
        //                canPrint = true;
        //            }

        //            else if (rbtFTK.Checked)
        //            {
        //                _BOOKNUM = txtbINdoc.Text;
        //                _SUPNAME = null;

        //                var selectedCheckBoxes = flpOpenPOs.Controls
        //                                                   .OfType<System.Windows.Forms.CheckBox>()
        //                                                   .Where(cb => cb.Checked)
        //                                                   .ToList();

        //                if (selectedCheckBoxes.Count == 0)
        //                {
        //                    MessageBox.Show("Please select a purchase order.", "No Selection",
        //                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    return;
        //                }

        //                if (selectedCheckBoxes.Count > 1)
        //                {
        //                    MessageBox.Show("Please select only one Purchase Order.", "Multiple Selection",
        //                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                    return;
        //                }

        //                // Safely extract Tag as dynamic without pattern matching
        //                dynamic selectedPO = selectedCheckBoxes[0].Tag;

        //                if (selectedPO != null)
        //                {
        //                    // <--- ADD THIS LOG TO VERIFY EXTRACTION --->
        //                    AppendLog($"[DEBUG SELECT] UI Text: '{selectedCheckBoxes[0].Text}' | Extracted OrdName: {selectedPO.OrdName}, OLINE: {selectedPO.OLINE}");
        //                    _ORDNAME = Convert.ToString(selectedPO.OrdName);
        //                    _OLINE = Convert.ToInt32(selectedPO.OLINE);
        //                    canPrint = true;
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Selected item does not contain valid PO data.", "Data Error",
        //                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    return;
        //                }
        //            }

        //            // --- START OF SAFE DISPATCH BLOCK ---
        //            try
        //            {
        //                // Freeze fields right before initiating network activity
        //                SetInputLockState(true);

        //                if (tbtOUT.Checked)
        //                {
        //                    // Create a new TDocument object for outgoing transactions
        //                    TDocument documentT = new TDocument
        //                    {
        //                        USERLOGIN = _OWNERLOGIN,
        //                        TYPE = "T", // Set the document type
        //                        CURDATE = DateTimeOffset.UtcNow,
        //                        WARHSNAME = selectedWarehouse.WARHSNAME,
        //                        BOOKNUM = _BOOKNUM, // Set the supplier number
        //                        TOWARHSNAME = "Flr",
        //                        TRANSORDER_T_SUBFORM = new List<TransOrder>
        //                {
        //                    new TransOrder
        //                    {
        //                        PARTNAME = txtbInputIPN.Text,
        //                        QUANT = int.Parse(txtbInputQty.Text),
        //                        PACKCODE = cmbPackCode.SelectedItem != null ? cmbPackCode.SelectedItem.ToString() : "Bag",
        //                        UNITNAME = "יח'"
        //                    }
        //                }
        //                    };
        //                    await WarehouseService.TransfertDocumentAsync(documentT, this, settings);
        //                }
        //                else
        //                {
        //                    // Create a new Document object for incoming and manufacturing transactions
        //                    Document Pdocument = new Document
        //                    {
        //                        TYPE = "P", // Set the document type
        //                        CURDATE = DateTimeOffset.UtcNow,
        //                        SUPNAME = _SUPNAME, // Set the supplier name
        //                        BOOKNUM = _BOOKNUM, // Set the supplier number
        //                        ORDNAME = _ORDNAME,
        //                        TOWARHSNAME = selectedWarehouse.WARHSNAME,
        //                        TRANSORDER_P_SUBFORM = new List<TransOrder>
        //                {
        //                    new TransOrder
        //                    {
        //                        PARTNAME = txtbInputIPN.Text,
        //                        QUANT = int.Parse(txtbInputQty.Text),
        //                        OKLINE = _OLINE,
        //                        PACKCODE = cmbPackCode.SelectedItem != null ? cmbPackCode.SelectedItem.ToString() : "Bag",
        //                        UNITNAME = "יח'"
        //                    }
        //                }
        //                    };
        //                    await WarehouseService.InsertDocumentAsync(Pdocument, this, settings);
        //                }


        //            }
        //            catch (Exception ex)
        //            {
        //                // Captures an unhandled thread crash or UI exception context 
        //                AppendLog($"UI execution encountered an issue: {ex.Message}\n", Color.Red);
        //            }
        //            finally
        //            {
        //                // This ALWAYS triggers when the awaits return or fail.
        //                // It cleanly unfreezes input states without risk of lockouts.
        //                SetInputLockState(false);
        //                // 2. Schedule focus after the UI message queue completes control state updates
        //                this.BeginInvoke(new System.Action(() =>
        //                {
        //                    if (lastUserInput != null && lastUserInput.CanFocus)
        //                    {
        //                        lastUserInput.Focus();
        //                        if (lastUserInput is TextBox tb)
        //                        {
        //                            tb.SelectAll(); // Convenient for barcode scanners/rapid entry
        //                        }
        //                    }
        //                }));
        //            }
        //            // --- END OF SAFE DISPATCH BLOCK ---
        //        }
        //        else
        //        {
        //            MessageBox.Show("Selected warehouse not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Please check data fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}


        private async void btnMFG_Click(object sender, EventArgs e)
        {
            await SubmitMfgAsync();
        }

        private async Task<bool> SubmitMfgAsync()
        {
            canPrint = false;

            if (!int.TryParse(txtbInputQty.Text, out int qty) || qty <= 0 || qty > 50000)
            {
                MessageBox.Show("Please check data fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cmbWarehouseList.SelectedItem == null || string.IsNullOrEmpty(txtbInputIPN.Text) ||
                string.IsNullOrEmpty(txtbInputMFPN.Text) || string.IsNullOrEmpty(txtbPartDescription.Text) ||
                string.IsNullOrEmpty(txtbManufacturer.Text))
            {
                MessageBox.Show("Please check data fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string selectedWarehouseName = cmbWarehouseList.SelectedItem.ToString().Split(' ')[0];
            var selectedWarehouse = loadedWareHouses.FirstOrDefault(w => w.WARHSNAME == selectedWarehouseName);
            if (selectedWarehouse == null)
            {
                MessageBox.Show("Selected warehouse not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string _BOOKNUM = string.Empty;
            string _OWNERLOGIN = "";
            string _SUPNAME = string.Empty;
            string _ORDNAME = string.Empty;
            int? _OLINE = null;
            bool allowPrintOnSuccess = false;

            if (rbtIN.Checked)
            {
                if (string.IsNullOrEmpty(txtbINdoc.Text))
                {
                    MessageBox.Show("Please enter the supplier document description", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtbINdoc.Focus();
                    return false;
                }
                _BOOKNUM = txtbINdoc.Text;
                _SUPNAME = "CLIENT";
                allowPrintOnSuccess = true;
            }
            else if (tbtOUT.Checked)
            {
                if (string.IsNullOrEmpty(txtbOUT.Text))
                {
                    MessageBox.Show("Please enter the requester", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtbOUT.Focus();
                    return false;
                }
                _BOOKNUM = txtbOUT.Text;
                _SUPNAME = "***";
            }
            else if (rbtMFG.Checked)
            {
                _BOOKNUM = "MFG";
                _SUPNAME = "MFG";
                allowPrintOnSuccess = true;
            }
            else if (rbtFTK.Checked)
            {
                _BOOKNUM = txtbINdoc.Text;
                _SUPNAME = null;

                var selectedCheckBoxes = flpOpenPOs.Controls
                    .OfType<System.Windows.Forms.CheckBox>()
                    .Where(cb => cb.Checked)
                    .ToList();

                if (selectedCheckBoxes.Count == 0)
                {
                    MessageBox.Show("Please select a purchase order.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (selectedCheckBoxes.Count > 1)
                {
                    MessageBox.Show("Please select only one Purchase Order.", "Multiple Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                dynamic selectedPO = selectedCheckBoxes[0].Tag;
                if (selectedPO == null)
                {
                    MessageBox.Show("Selected item does not contain valid PO data.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                AppendLog($"[DEBUG SELECT] UI Text: '{selectedCheckBoxes[0].Text}' | Extracted OrdName: {selectedPO.OrdName}, OLINE: {selectedPO.OLINE}");
                _ORDNAME = Convert.ToString(selectedPO.OrdName);
                _OLINE = Convert.ToInt32(selectedPO.OLINE);
                allowPrintOnSuccess = true;
            }

            try
            {
                SetInputLockState(true);

                if (tbtOUT.Checked)
                {
                    TDocument documentT = new TDocument
                    {
                        USERLOGIN = _OWNERLOGIN,
                        TYPE = "T",
                        CURDATE = DateTimeOffset.UtcNow,
                        WARHSNAME = selectedWarehouse.WARHSNAME,
                        BOOKNUM = _BOOKNUM,
                        TOWARHSNAME = "Flr",
                        TRANSORDER_T_SUBFORM = new List<TransOrder>
                {
                    new TransOrder
                    {
                        PARTNAME = txtbInputIPN.Text,
                        QUANT = qty,
                        PACKCODE = cmbPackCode.SelectedItem != null ? cmbPackCode.SelectedItem.ToString() : "Bag",
                        UNITNAME = "יח'"
                    }
                }
                    };
                    await WarehouseService.TransfertDocumentAsync(documentT, this, settings);
                }
                else
                {
                    Document Pdocument = new Document
                    {
                        TYPE = "P",
                        CURDATE = DateTimeOffset.UtcNow,
                        SUPNAME = _SUPNAME,
                        BOOKNUM = _BOOKNUM,
                        ORDNAME = _ORDNAME,
                        TOWARHSNAME = selectedWarehouse.WARHSNAME,
                        TRANSORDER_P_SUBFORM = new List<TransOrder>
                {
                    new TransOrder
                    {
                        PARTNAME = txtbInputIPN.Text,
                        QUANT = qty,
                        OKLINE = _OLINE,
                        PACKCODE = cmbPackCode.SelectedItem != null ? cmbPackCode.SelectedItem.ToString() : "Bag",
                        UNITNAME = "יח'"
                    }
                }
                    };
                    await WarehouseService.InsertDocumentAsync(Pdocument, this, settings);
                }

                canPrint = allowPrintOnSuccess;
                return true;
            }
            catch (Exception ex)
            {
                canPrint = false;
                AppendLog($"UI execution encountered an issue: {ex.Message}\n", Color.Red);
                return false;
            }
            finally
            {
                SetInputLockState(false);
                this.BeginInvoke(new System.Action(() =>
                {
                    if (lastUserInput != null && lastUserInput.CanFocus)
                    {
                        lastUserInput.Focus();
                        if (lastUserInput is TextBox tb)
                        {
                            tb.SelectAll();
                        }
                    }
                }));
            }
        }
        private void SetInputLockState(bool isLocked)
        {
            // Disable or enable the inputs
            txtbInputIPN.Enabled = !isLocked;
            txtbInputMFPN.Enabled = !isLocked;
            txtbPartDescription.Enabled = !isLocked;
            txtbManufacturer.Enabled = !isLocked;
            txtbInputQty.Enabled = !isLocked;
            txtbPART.Enabled = !isLocked;

            // Disable the button to prevent double-submissions
            btnMFG.Enabled = !isLocked;

            // Optional: Visual cue to let users know it's working
            this.Cursor = isLocked ? Cursors.WaitCursor : Cursors.Default;
        }


        private void rbtIN_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtIN.Checked)
            {
                string generatedDate = DateTime.Now.ToString("yy00MMdd");
                txtbINdoc.Text = ($"WR{generatedDate}");
                btnMFG.Text = "INCOMING";
                btnMFG.Update();
                txtbINdoc.ReadOnly = false;
                txtbINdoc.Focus();
            }
            else
            {
                txtbINdoc.ReadOnly = true;
                // btnMFG.Text = "";
            }
        }
        private void tbtOUT_CheckedChanged(object sender, EventArgs e)
        {
            if (tbtOUT.Checked)
            {
                btnMFG.Text = "OUTGOING";
                btnMFG.Update();
                txtbOUT.ReadOnly = false;
                txtbINdoc.Text = string.Empty;
                cbmOUT.DroppedDown = true;
                txtbOUT.Focus();
            }
            else
            {
                txtbOUT.Text = string.Empty;
                txtbOUT.ReadOnly = true;
                // btnMFG.Text = "";
            }
        }
        private void rbtMFG_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtMFG.Checked)
            {
                btnMFG.Text = "MFG";
                btnMFG.Update();
                txtbOUT.Text = string.Empty;
                txtbOUT.ReadOnly = true;
                txtbINdoc.Text = string.Empty;
                txtbINdoc.ReadOnly = true;
            }
            else
            {
                // btnMFG.Text = "";
            }
        }
        //private void rbtFTK_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (rbtFTK.Checked)
        //    {
        //        string generatedDate = DateTime.Now.ToString("yy00MMdd");
        //        txtbINdoc.Text = ($"FTK{generatedDate}");
        //        btnMFG.Text = "FTK";
        //        btnMFG.Update();
        //        txtbOUT.ReadOnly = true;
        //        txtbINdoc.ReadOnly = true;

        //        bool flowControl = await GetTheOpenPOforTheIPN();
        //        if (!flowControl)
        //        {
        //            return;
        //        }
        //    }
        //    else
        //    {
        //        // btnMFG.Text = "";
        //    }
        //}

        private async void rbtFTK_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtFTK.Checked)
            {
                string generatedDate = DateTime.Now.ToString("yy00MMdd");
                txtbINdoc.Text = $"FTK{generatedDate}";
                btnMFG.Text = "FTK";
                btnMFG.Update();
                txtbOUT.ReadOnly = true;
                txtbINdoc.ReadOnly = true;

                bool flowControl = await GetTheOpenPOforTheIPN();
                if (!flowControl)
                {
                    return;
                }
            }
            else
            {
                // btnMFG.Text = "";
            }
        }

        private async void btnBULKinsert_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Excel Files|*.xlsm;*.xlsx";
                openFileDialog.Title = "Select an Excel File";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    await BulkInsertIntoDB(filePath);
                }
            }
        }


        int insertedRowsCount { get; set; }
        int addedNewMFPNaltsCount { get; set; }

        private async Task BulkInsertIntoDB(string filePath)
        {
            insertedRowsCount = 0;
            addedNewMFPNaltsCount = 0;
            int totalRowsCount = 0;

            try
            {
                var fileInfo = new FileInfo(filePath);
                using (var package = new ExcelPackage(fileInfo))
                {
                    var worksheet = package.Workbook.Worksheets[0]; // Assuming data is in the first worksheet
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;

                    // Read header row to get column indices
                    Dictionary<string, int> columnIndices = new Dictionary<string, int>();
                    for (int col = 1; col <= colCount; col++)
                    {
                        string columnName = worksheet.Cells[1, col].Text.Trim();
                        columnIndices[columnName] = col;
                    }

                    int partNameCol = columnIndices["IPN"];
                    int partDesCol = columnIndices["Description"];
                    int partMFPNCol = columnIndices["MFPN"];
                    int partMNFDesCol = columnIndices["Manufacturer"];

                    for (int row = 2; row <= rowCount; row++) // Skip header
                    {
                        totalRowsCount++;

                        string partName = worksheet.Cells[row, partNameCol].Text.Trim();
                        string partDes = worksheet.Cells[row, partDesCol].Text.Trim();
                        string partMFPN = worksheet.Cells[row, partMFPNCol].Text.Trim().ToUpper();
                        string partMNFDes = worksheet.Cells[row, partMNFDesCol].Text.Trim().ToUpper();

                        // Validate required fields
                        if (string.IsNullOrEmpty(partName) || string.IsNullOrEmpty(partDes) ||
                            string.IsNullOrEmpty(partMFPN) || string.IsNullOrEmpty(partMNFDes))
                        {
                            AppendLog($"Row {row}: Missing required fields, skipping.", Color.OrangeRed);
                            continue;
                        }

                        // Truncate MNFDES to fit DB limits
                        if (partMNFDes.Length > 32)
                            partMNFDes = partMNFDes.Substring(0, 32);

                        try
                        {
                            var stopwatch = Stopwatch.StartNew();

                            // Call the new reusable function
                            await InsertOrUpdateLogPartAsync(partName, partDes, partMFPN, partMNFDes);

                            stopwatch.Stop();
                            UpdatePing(stopwatch.ElapsedMilliseconds);


                            AppendLog($"Row {row}: Successfully processed {partName}, {partDes}, {partMFPN}, {partMNFDes}", Color.Gray);
                        }
                        catch (Exception ex)
                        {
                            AppendLog($"Row {row}: Failed to process {partName}. Exception: {ex.Message}", Color.Red);
                        }
                    }

                    MessageBox.Show($"Bulk insert completed. \n {insertedRowsCount} rows inserted \n {addedNewMFPNaltsCount} rows updated of \n {totalRowsCount} total rows in file.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while reading the Excel file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearIpnFilter_Click(object sender, EventArgs e)
        {
            txtbFilterIPN.Clear();
            dataView.RowFilter = string.Empty; // Clear the filter
            txtbFilterIPN.Focus();
            ColorTheRows(dataGridView1);
        }
        private async void btnGetMFPNs_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                await ExtractMFPNForRow(row);
            }
        }

        private void txtbDecoder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lastUserInput = txtbDecoder;
                string decoderText = txtbDecoder.Text;
                string preCode = cmbPreCode.Text;
                string postCode = cmbPostCode.Text;
                if (!string.IsNullOrEmpty(preCode) && !string.IsNullOrEmpty(postCode))
                {
                    int startIndex = decoderText.IndexOf(preCode) + preCode.Length;
                    int endIndex = decoderText.IndexOf(postCode, startIndex);
                    if (startIndex >= preCode.Length && endIndex > startIndex)
                    {
                        string extractedText = decoderText.Substring(startIndex, endIndex - startIndex);
                        txtbInputMFPN.Text = extractedText;
                        txtbInputMFPN.Focus();
                        // Simulate ENTER key press on txtbInputMFPN
                        txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), txtbDecoder);
                        txtbDecoder.Clear();
                        lastUserInput.Focus();
                    }
                    else
                    {
                        MessageBox.Show("PreCode or PostCode not found in the input text.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (!string.IsNullOrEmpty(preCode))
                {
                    int startIndex = decoderText.IndexOf(preCode) + preCode.Length;
                    if (startIndex >= preCode.Length)
                    {
                        string extractedText = decoderText.Substring(startIndex);
                        txtbInputMFPN.Text = extractedText;
                        txtbInputMFPN.Focus();
                        // Simulate ENTER key press on txtbInputMFPN
                        txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), txtbDecoder);
                        txtbDecoder.Clear();
                        lastUserInput.Focus();
                    }
                    else
                    {
                        MessageBox.Show("PreCode not found in the input text.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (!string.IsNullOrEmpty(postCode))
                {
                    int endIndex = decoderText.IndexOf(postCode);
                    if (endIndex > 0)
                    {
                        string extractedText = decoderText.Substring(0, endIndex);
                        txtbInputMFPN.Text = extractedText;
                        txtbInputMFPN.Focus();
                        // Simulate ENTER key press on txtbInputMFPN
                        txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), txtbDecoder);
                        txtbDecoder.Clear();
                        lastUserInput.Focus();
                    }
                    else
                    {
                        MessageBox.Show("PostCode not found in the input text.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please select at least one of PreCode or PostCode.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void txtbDecodeIPN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string unprefixedIPN = txtbDecodeIPN.Text;
                string prefix = txtbPrefix.Text;
                // Determine the appropriate separator based on the first row of dataGridView1
                string separator = "_"; // Default separator
                if (dataGridView1.Rows.Count > 0)
                {
                    var firstRow = dataGridView1.Rows[0];
                    if (firstRow.Cells["PARTNAME"].Value != null)
                    {
                        string firstRowPartName = firstRow.Cells["PARTNAME"].Value.ToString();
                        if (firstRowPartName.Length > 3 && firstRowPartName[3] == '-')
                        {
                            separator = "-";
                        }
                    }
                }
                // Construct the valid IPN using the prefix and the unprefixed IPN
                string validIPN = $"{prefix}{separator}{unprefixedIPN}";
                // Copy the constructed IPN into the txtbInputIPN textbox
                txtbInputIPN.Text = validIPN;
                // Simulate ENTER key press on txtbInputIPN to trigger the original logic
                txtbInputIPN_KeyDown(txtbInputIPN, new KeyEventArgs(Keys.Enter));
                // Clear the txtbDecodeIPN textbox
                txtbDecodeIPN.Clear();
                lastUserInput = txtbDecodeIPN;
            }
        }
        private void txtbINdoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtbINdoc.Text != string.Empty)
            {
                txtbInputQty.Focus();
            }
        }
        private void chkbNoSticker_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbNoSticker.Checked)
            {
                chkbNoSticker.BackColor = Color.IndianRed;
            }
        }
        //private void cbmOUT_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if(cbmOUT.SelectedItem.Equals("SENT TO"))
        //    {
        //        string clientName = cmbWarehouseList.SelectedItem.ToString().Substring(10).Trim();
        //        txtbOUT.Text = cbmOUT.SelectedItem + " "+ clientName;
        //    }
        //    else
        //    {
        //        txtbOUT.Text = cbmOUT.SelectedItem.ToString();
        //    }
        //    txtbInputIPN.Focus();
        //}
        private void cbmOUT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbmOUT.SelectedItem.Equals("SENT TO"))
            {
                // Open the provided link in the default browser
                string url = "https://p.priority-connect.online/webui/openmail.htm?tenant=zad51&priority:priform@DOCUMENTS_D:NEW:a020522:tabzad51.ini:1";
                try
                {
                    var process = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName = url,
                            UseShellExecute = true // Ensures the URL is opened in the default browser
                        }
                    };
                    process.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open the link: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                txtbOUT.Text = cbmOUT.SelectedItem.ToString();
            }
            txtbInputIPN.Focus();
        }
        private async void txtbInputMFPN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && sender == txtbInputMFPN)
            {
                txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), sender as TextBox);
                //lastUserInput.Focus();



            }
        }
        //private void btnPrintStock_Click(object sender, EventArgs e)
        //{
        //    // Get the selected warehouse name
        //    string selectedWarehouseName = GetSelectedWarehouseName();
        //    if (string.IsNullOrEmpty(selectedWarehouseName))
        //    {
        //        MessageBox.Show("Please select a warehouse.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }
        //    // Generate HTML report
        //    AppendLog($"Generating HTML report for {selectedWarehouseName} \n");
        //    string _fileTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm");
        //    string filename = $"\\\\dbr1\\Data\\WareHouse\\2025\\WHsearcher\\{selectedWarehouseName}_StockReport_{_fileTimeStamp}.html";
        //    GenerateHTMLFromDataGridView(filename, dataGridView1, $"{selectedWarehouseName} Stock Report {_fileTimeStamp}");
        //    // Open the file in default browser
        //    var p = new Process();
        //    p.StartInfo = new ProcessStartInfo(filename)
        //    {
        //        UseShellExecute = true
        //    };
        //    p.Start();
        //}


        private async void btnPrintStock_Click(object sender, EventArgs e)
        {
            string selectedWarehouseName = GetSelectedWarehouseName();
            if (string.IsNullOrEmpty(selectedWarehouseName))
            {
                MessageBox.Show("Please select a warehouse.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                btnPrintStock.Enabled = false;
                Cursor = Cursors.WaitCursor;

                // Extract client prefix (e.g., "AVP" from "AVP" or "AVP Warehouse")
                string warehousePrefix = selectedWarehouseName.Split(new[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim();

                AppendLog($"Fetching stock balances for warehouse {selectedWarehouseName} (Prefix: {warehousePrefix})...\n");

                // 1. Fetch Balances via WAREHOUSES expanding WARHSBAL_SUBFORM
                string balanceUrl = $"{baseUrl}/WAREHOUSES?$filter=WARHSNAME eq '{Uri.EscapeDataString(selectedWarehouseName)}'" +
                                    $"&$select=WARHSNAME" +
                                    $"&$expand=WARHSBAL_SUBFORM($filter=BALANCE gt 0;$select=PARTNAME,PARTDES,BALANCE,CDATE,PART)";

                string balanceResponseBody = await ExecuteWithPooledClientAsync(async client =>
                {
                    using var response = await client.GetAsync(balanceUrl);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                });

                var root = Newtonsoft.Json.Linq.JObject.Parse(balanceResponseBody);
                var warehouseObj = (root["value"] as Newtonsoft.Json.Linq.JArray)?.FirstOrDefault();
                var balancesArray = warehouseObj?["WARHSBAL_SUBFORM"] as Newtonsoft.Json.Linq.JArray;

                if (balancesArray == null || balancesArray.Count == 0)
                {
                    AppendLog($"No active stock found in warehouse {selectedWarehouseName}.\n");
                    MessageBox.Show($"Warehouse '{selectedWarehouseName}' currently has no positive stock balances.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 2. Filter strictly by warehouse prefix & consolidate serialized/work-order split lines
                var consolidated = balancesArray
                    .Where(b =>
                    {
                        string pName = (string)b["PARTNAME"] ?? string.Empty;
                        return !string.IsNullOrEmpty(pName) &&
                               pName.StartsWith(warehousePrefix, StringComparison.OrdinalIgnoreCase);
                    })
                    .GroupBy(b => (string)b["PARTNAME"])
                    .Select(g => new
                    {
                        PartName = g.Key,
                        PartDes = (string)g.First()["PARTDES"] ?? string.Empty,
                        CDate = ((string)g.First()["CDATE"] ?? string.Empty).Length >= 10
                                ? ((string)g.First()["CDATE"]).Substring(0, 10)
                                : ((string)g.First()["CDATE"] ?? string.Empty),
                        TotalBalance = g.Sum(b => (int?)b["BALANCE"] ?? 0)
                    })
                    .Where(x => x.TotalBalance > 0)
                    .OrderByDescending(x => x.TotalBalance)
                    .ToList();

                if (consolidated.Count == 0)
                {
                    AppendLog($"No matching stock found starting with prefix '{warehousePrefix}' in {selectedWarehouseName}.\n");
                    MessageBox.Show($"No active stock matching prefix '{warehousePrefix}' found in warehouse '{selectedWarehouseName}'.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                AppendLog($"Found {consolidated.Count} matching items. Fetching manufacturer part numbers (batched)...\n");

                // 3. Batch-fetch MFPNs from PARTMNFONE (30 items per request to keep URI length safe)
                var mfpnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                int chunkSize = 40;
                var partBatches = consolidated.Select(x => x.PartName).Chunk(chunkSize);

                foreach (var batch in partBatches)
                {
                    string partFilters = string.Join(" or ", batch.Select(p => $"PARTNAME eq '{Uri.EscapeDataString(p)}'"));
                    string mfpnUrl = $"{baseUrl}/PARTMNFONE?$filter=({partFilters})&$select=PARTNAME,MNFPARTNAME";

                    try
                    {
                        string mfpnResponseBody = await ExecuteWithPooledClientAsync(async client =>
                        {
                            using var response = await client.GetAsync(mfpnUrl);
                            response.EnsureSuccessStatusCode();
                            return await response.Content.ReadAsStringAsync();
                        });

                        var mfpnRoot = Newtonsoft.Json.Linq.JObject.Parse(mfpnResponseBody);
                        var mfpnItems = mfpnRoot["value"] as Newtonsoft.Json.Linq.JArray;

                        if (mfpnItems != null)
                        {
                            foreach (var item in mfpnItems)
                            {
                                string pName = (string)item["PARTNAME"];
                                string mfpn = (string)item["MNFPARTNAME"];

                                if (!string.IsNullOrEmpty(pName) && !string.IsNullOrEmpty(mfpn) && !mfpnMap.ContainsKey(pName))
                                {
                                    mfpnMap[pName] = mfpn;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AppendLog($"Warning: MFPN batch fetch failed: {ex.Message}\n");
                    }
                }

                // 4. Build detached in-memory virtual DataGridView matching your report structure
                using (var tempGrid = new DataGridView())
                {
                    tempGrid.Columns.Add("PARTNAME", "Part Name");
                    tempGrid.Columns.Add("MFPN", "Manufacturer P/N");
                    tempGrid.Columns.Add("PARTDES", "Description");
                    tempGrid.Columns.Add("BALANCE", "Balance");
                    tempGrid.Columns.Add("CDATE", "Date");

                    foreach (var item in consolidated)
                    {
                        mfpnMap.TryGetValue(item.PartName, out string mfpn);
                        tempGrid.Rows.Add(item.PartName, mfpn ?? string.Empty, item.PartDes, item.TotalBalance, item.CDate);
                    }

                    // 5. Generate and open the HTML report via your existing generator
                    string fileTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm");
                    string networkDir = @"\\dbr1\Data\WareHouse\2025\WHsearcher";
                    if (!Directory.Exists(networkDir)) Directory.CreateDirectory(networkDir);

                    string filename = Path.Combine(networkDir, $"{selectedWarehouseName}_StockReport_{fileTimeStamp}.html");

                    AppendLog($"Generating HTML report at {filename}...\n");
                    GenerateHTMLFromDataGridView(filename, tempGrid, $"{selectedWarehouseName} Stock Report {fileTimeStamp}");

                    var p = new Process
                    {
                        StartInfo = new ProcessStartInfo(filename) { UseShellExecute = true }
                    };
                    p.Start();
                    AppendLog($"Report generated and opened successfully.\n");
                }
            }
            catch (HttpRequestException ex)
            {
                AppendLog($"Request error: {ex.Message}\n");
                MessageBox.Show($"API request failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                AppendLog($"Processing error: {ex.Message}\n");
                MessageBox.Show($"Failed to generate report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnPrintStock.Enabled = true;
                Cursor = Cursors.Default;
            }
        }













        private void GenerateHTMLFromDataGridView(string filename, DataGridView dataGridView, string reportTitle)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine("<html style='text-align:center;background-color:gray;color:white;'>");
                writer.WriteLine("<head>");
                writer.WriteLine("<title>Stock Report</title>");
                writer.WriteLine("<style>");
                writer.WriteLine("table { border-collapse: collapse; width: 100%; border: solid 1px; }");
                writer.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: center;}");
                writer.WriteLine("th { cursor: pointer; position: sticky; top: 0; background: black; z-index: 1; }");
                writer.WriteLine(".green { background-color: lightgreen; color: black; }");
                writer.WriteLine(".zero { background-color: indianred; color: white; }");
                writer.WriteLine(".negative { background-color: red; color: white; }");
                writer.WriteLine(".header-table td { font-size: 2em; font-weight: bold; }");
                writer.WriteLine("</style>");
                writer.WriteLine("<script>");
                writer.WriteLine("function filterTable() {");
                writer.WriteLine("  var input, filter, table, tr, td, i, j, txtValue;");
                writer.WriteLine("  input = document.getElementById('searchInput');");
                writer.WriteLine("  filter = input.value.toLowerCase();");
                writer.WriteLine("  table = document.getElementById('stockTable');");
                writer.WriteLine("  tr = table.getElementsByTagName('tr');");
                writer.WriteLine("  for (i = 1; i < tr.length; i++) {");
                writer.WriteLine("    tr[i].style.display = 'none';");
                writer.WriteLine("    td = tr[i].getElementsByTagName('td');");
                writer.WriteLine("    for (j = 0; j < td.length; j++) {");
                writer.WriteLine("      if (td[j]) {");
                writer.WriteLine("        txtValue = td[j].textContent || td[j].innerText;");
                writer.WriteLine("        if (txtValue.toLowerCase().indexOf(filter) > -1) {");
                writer.WriteLine("          tr[i].style.display = '';");
                writer.WriteLine("          break;");
                writer.WriteLine("        }");
                writer.WriteLine("      }");
                writer.WriteLine("    }");
                writer.WriteLine("  }");
                writer.WriteLine("}");
                writer.WriteLine("function clearSearch() {");
                writer.WriteLine("  document.getElementById('searchInput').value = '';");
                writer.WriteLine("  filterTable();");
                writer.WriteLine("}");
                writer.WriteLine("function sortTable(n, isNumeric) {");
                writer.WriteLine("  var table, rows, switching, i, x, y, shouldSwitch, dir, switchcount = 0;");
                writer.WriteLine("  table = document.getElementById('stockTable');");
                writer.WriteLine("  switching = true;");
                writer.WriteLine("  dir = 'asc';");
                writer.WriteLine("  while (switching) {");
                writer.WriteLine("    switching = false;");
                writer.WriteLine("    rows = table.rows;");
                writer.WriteLine("    for (i = 1; i < (rows.length - 1); i++) {");
                writer.WriteLine("      shouldSwitch = false;");
                writer.WriteLine("      x = rows[i].getElementsByTagName('TD')[n];");
                writer.WriteLine("      y = rows[i + 1].getElementsByTagName('TD')[n];");
                writer.WriteLine("      if (isNumeric) {");
                writer.WriteLine("        if (dir == 'asc') {");
                writer.WriteLine("          if (parseFloat(x.innerHTML) > parseFloat(y.innerHTML)) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        } else if (dir == 'desc') {");
                writer.WriteLine("          if (parseFloat(x.innerHTML) < parseFloat(y.innerHTML)) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        }");
                writer.WriteLine("      } else {");
                writer.WriteLine("        if (dir == 'asc') {");
                writer.WriteLine("          if (x.innerHTML.toLowerCase() > y.innerHTML.toLowerCase()) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        } else if (dir == 'desc') {");
                writer.WriteLine("          if (x.innerHTML.toLowerCase() < y.innerHTML.toLowerCase()) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        }");
                writer.WriteLine("      }");
                writer.WriteLine("    }");
                writer.WriteLine("    if (shouldSwitch) {");
                writer.WriteLine("      rows[i].parentNode.insertBefore(rows[i + 1], rows[i]);");
                writer.WriteLine("      switching = true;");
                writer.WriteLine("      switchcount ++;");
                writer.WriteLine("    } else {");
                writer.WriteLine("      if (switchcount == 0 && dir == 'asc') {");
                writer.WriteLine("        dir = 'desc';");
                writer.WriteLine("        switching = true;");
                writer.WriteLine("      }");
                writer.WriteLine("    }");
                writer.WriteLine("  }");
                writer.WriteLine("}");
                writer.WriteLine("</script>");
                writer.WriteLine("</head>");
                writer.WriteLine("<body>");
                writer.WriteLine($"<h1>{reportTitle}</h1>");
                // Calculate the total balance
                int totalBalance = dataGridView.Rows.Cast<DataGridViewRow>()
                    .Sum(row => Convert.ToInt32(row.Cells["BALANCE"].Value));
                writer.WriteLine($"<div>Displaying {dataGridView.RowCount} rows. Total Balance:{totalBalance} items</div>");
                writer.WriteLine("<input type='text' id='searchInput' onkeyup='filterTable()' placeholder='Search for keywords..' style='margin-bottom: 10px;'>");
                writer.WriteLine("<button onclick='clearSearch()'>Clear</button>");
                writer.WriteLine("<table id='stockTable'>");
                writer.WriteLine("<tr>");
                // Add table headers
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    bool isNumeric = column.Name == "BALANCE" || column.Name == "PART";
                    writer.WriteLine($"<th onclick='sortTable({column.Index}, {isNumeric.ToString().ToLower()})'>{column.HeaderText}</th>");
                }
                writer.WriteLine("</tr>");
                // Order the rows by BALANCE column values in descending order
                var orderedRows = dataGridView.Rows.Cast<DataGridViewRow>()
                    .OrderByDescending(r => Convert.ToInt32(r.Cells["BALANCE"].Value))
                    .ToList();
                // Add table rows
                foreach (DataGridViewRow row in orderedRows)
                {
                    writer.WriteLine("<tr>");
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        string cellValue = cell.Value?.ToString() ?? string.Empty;
                        string cellClass = string.Empty;
                        if (cell.OwningColumn.Name == "BALANCE" && int.TryParse(cellValue, out int balanceValue))
                        {
                            if (balanceValue > 0)
                            {
                                cellClass = "green";
                            }
                            else if (balanceValue == 0)
                            {
                                cellClass = "zero";
                            }
                            else
                            {
                                cellClass = "negative";
                            }
                        }
                        writer.WriteLine($"<td class='{cellClass}'>{cellValue}</td>");
                    }
                    writer.WriteLine("</tr>");
                }
                writer.WriteLine("</table>");
                writer.WriteLine("</body>");
                writer.WriteLine("</html>");
            }
        }
        private string GetSelectedWarehouseName()
        {
            if (cmbWarehouseList.SelectedIndex >= 0)
            {
                string selectedItem = cmbWarehouseList.SelectedItem.ToString();
                return selectedItem.Split('-')[0].Trim();
            }
            return null;
        }
        private void btnPrintIPNmoves_Click(object sender, EventArgs e)
        {
            // Get the IPN from groupBox4.Text
            string ipn = groupBox4.Text.Replace("Stock Movements for ", "").Trim();
            if (string.IsNullOrEmpty(ipn))
            {
                MessageBox.Show("No IPN found in the group box title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Get the balance for the IPN from dataGridView1
            int balance = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["PARTNAME"].Value.ToString() == ipn)
                {
                    balance = Convert.ToInt32(row.Cells["BALANCE"].Value);
                    break;
                }
            }
            // Generate HTML report
            AppendLog($"Generating HTML report for stock movements of {ipn} \n");
            string _fileTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm");
            string filename = $"\\\\dbr1\\Data\\WareHouse\\2025\\WHsearcher\\{ipn}_StockMovements_{_fileTimeStamp}.html";
            GenerateHTMLFromDataGridView(filename, dataGridView2, $"STOCK MOVEMENTS FOR {ipn}", balance);
            // Open the file in default browser
            var p = new Process();
            p.StartInfo = new ProcessStartInfo(filename)
            {
                UseShellExecute = true
            };
            p.Start();
        }
        private void GenerateHTMLFromDataGridView(string filename, DataGridView dataGridView, string reportTitle, int balance)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine("<html style='text-align:center;background-color:gray;color:white;'>");
                writer.WriteLine("<head>");
                writer.WriteLine("<title>Stock Movements Report</title>");
                writer.WriteLine("<style>");
                writer.WriteLine("table { border-collapse: collapse; width: 100%; border: solid 1px; }");
                writer.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: center;}");
                writer.WriteLine("th { cursor: pointer; position: sticky; top: 0; background: black; z-index: 1; }");
                writer.WriteLine(".green { background-color: lightgreen; color: black; }");
                writer.WriteLine(".zero { background-color: indianred; color: white; }");
                writer.WriteLine(".negative { background-color: red; color: white; }");
                writer.WriteLine(".header-table td { font-size: 2em; font-weight: bold; }");
                writer.WriteLine("</style>");
                writer.WriteLine("<script>");
                writer.WriteLine("function filterTable() {");
                writer.WriteLine("  var input, filter, table, tr, td, i, j, txtValue;");
                writer.WriteLine("  input = document.getElementById('searchInput');");
                writer.WriteLine("  filter = input.value.toLowerCase();");
                writer.WriteLine("  table = document.getElementById('stockTable');");
                writer.WriteLine("  tr = table.getElementsByTagName('tr');");
                writer.WriteLine("  for (i = 1; i < tr.length; i++) {");
                writer.WriteLine("    tr[i].style.display = 'none';");
                writer.WriteLine("    td = tr[i].getElementsByTagName('td');");
                writer.WriteLine("    for (j = 0; j < td.length; j++) {");
                writer.WriteLine("      if (td[j]) {");
                writer.WriteLine("        txtValue = td[j].textContent || td[j].innerText;");
                writer.WriteLine("        if (txtValue.toLowerCase().indexOf(filter) > -1) {");
                writer.WriteLine("          tr[i].style.display = '';");
                writer.WriteLine("          break;");
                writer.WriteLine("        }");
                writer.WriteLine("      }");
                writer.WriteLine("    }");
                writer.WriteLine("  }");
                writer.WriteLine("}");
                writer.WriteLine("function clearSearch() {");
                writer.WriteLine("  document.getElementById('searchInput').value = '';");
                writer.WriteLine("  filterTable();");
                writer.WriteLine("}");
                writer.WriteLine("function sortTable(n, isNumeric) {");
                writer.WriteLine("  var table, rows, switching, i, x, y, shouldSwitch, dir, switchcount = 0;");
                writer.WriteLine("  table = document.getElementById('stockTable');");
                writer.WriteLine("  switching = true;");
                writer.WriteLine("  dir = 'asc';");
                writer.WriteLine("  while (switching) {");
                writer.WriteLine("    switching = false;");
                writer.WriteLine("    rows = table.rows;");
                writer.WriteLine("    for (i = 1; i < (rows.length - 1); i++) {");
                writer.WriteLine("      shouldSwitch = false;");
                writer.WriteLine("      x = rows[i].getElementsByTagName('TD')[n];");
                writer.WriteLine("      y = rows[i + 1].getElementsByTagName('TD')[n];");
                writer.WriteLine("      if (isNumeric) {");
                writer.WriteLine("        if (dir == 'asc') {");
                writer.WriteLine("          if (parseFloat(x.innerHTML) > parseFloat(y.innerHTML)) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        } else if (dir == 'desc') {");
                writer.WriteLine("          if (parseFloat(x.innerHTML) < parseFloat(y.innerHTML)) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        }");
                writer.WriteLine("      } else {");
                writer.WriteLine("        if (dir == 'asc') {");
                writer.WriteLine("          if (x.innerHTML.toLowerCase() > y.innerHTML.toLowerCase()) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        } else if (dir == 'desc') {");
                writer.WriteLine("          if (x.innerHTML.toLowerCase() < y.innerHTML.toLowerCase()) {");
                writer.WriteLine("            shouldSwitch = true;");
                writer.WriteLine("            break;");
                writer.WriteLine("          }");
                writer.WriteLine("        }");
                writer.WriteLine("      }");
                writer.WriteLine("    }");
                writer.WriteLine("    if (shouldSwitch) {");
                writer.WriteLine("      rows[i].parentNode.insertBefore(rows[i + 1], rows[i]);");
                writer.WriteLine("      switching = true;");
                writer.WriteLine("      switchcount ++;");
                writer.WriteLine("    } else {");
                writer.WriteLine("      if (switchcount == 0 && dir == 'asc') {");
                writer.WriteLine("        dir = 'desc';");
                writer.WriteLine("        switching = true;");
                writer.WriteLine("      }");
                writer.WriteLine("    }");
                writer.WriteLine("  }");
                writer.WriteLine("}");
                writer.WriteLine("</script>");
                writer.WriteLine("</head>");
                writer.WriteLine("<body>");
                writer.WriteLine($"<h1>{reportTitle}</h1>");
                int intRowsDisplayed = 0;
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.Cells["DOCDES"].Value.ToString() != "קיזוז אוטומטי")
                    {
                        intRowsDisplayed++;
                    }
                }
                writer.WriteLine($"<div>Displaying {intRowsDisplayed} rows</div>");
                writer.WriteLine("<input type='text' id='searchInput' onkeyup='filterTable()' placeholder='Search for keywords..' style='margin-bottom: 10px;'>");
                writer.WriteLine("<button onclick='clearSearch()'>Clear</button>");
                // Generate the "CURRENT STOCK TABLE"
                writer.WriteLine($"<h2>Current Stock : {balance}</h2>");
                writer.WriteLine("<table id='currentStockTable'>");
                writer.WriteLine("<tr>");
                // Add table headers
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    bool isNumeric = column.Name == "TQUANT";
                    writer.WriteLine($"<th onclick='sortTable({column.Index}, {isNumeric.ToString().ToLower()})'>{column.HeaderText}</th>");
                }
                writer.WriteLine("</tr>");


                var currentStockRows = new List<DataGridViewRow>();
                var processedRows = new HashSet<DataGridViewRow>(); // To track rows that have been matched

                // Step 1: Order rows by date
                var sortedRows = dataGridView.Rows.Cast<DataGridViewRow>()
                    .OrderBy(row => DateTime.Parse(row.Cells["UDATE"].Value?.ToString() ?? DateTime.MinValue.ToString()))
                    .ToList();

                // Step 2: Find the "IC" document and filter out rows before its date
                DateTime? icDate = null;
                foreach (var row in sortedRows)
                {
                    string rowDocType = row.Cells["LOGDOCNO"].Value?.ToString() ?? string.Empty;
                    if (rowDocType.StartsWith("IC"))
                    {
                        icDate = DateTime.Parse(row.Cells["UDATE"].Value?.ToString() ?? DateTime.MinValue.ToString());
                        break; // Only consider the first "IC" document
                    }
                }

                // Filter out rows that occurred before the "IC" document
                if (icDate.HasValue)
                {
                    sortedRows = sortedRows
                        .Where(row => DateTime.Parse(row.Cells["UDATE"].Value?.ToString() ?? DateTime.MinValue.ToString()) >= icDate.Value)
                        .ToList();
                }

                // Step 3: Process the remaining rows
                foreach (var row in sortedRows)
                {
                    if (row.Cells["DOCDES"].Value.ToString() == "קיזוז אוטומטי")
                    {
                        continue;
                    }

                    string rowDocType = row.Cells["LOGDOCNO"].Value?.ToString() ?? string.Empty;

                    if (rowDocType.StartsWith("GR") && int.TryParse(row.Cells["TQUANT"].Value?.ToString(), out int balanceValue) && balanceValue > 0)
                    {
                        // Check if this row has a matching outgoing movement
                        bool hasOutgoingMovement = false;

                        foreach (var potentialMatch in sortedRows)
                        {
                            if (processedRows.Contains(potentialMatch)) continue; // Skip already processed rows

                            string potentialDocType = potentialMatch.Cells["LOGDOCNO"].Value?.ToString() ?? string.Empty;

                            if ((potentialDocType.StartsWith("ROB") || potentialDocType.StartsWith("SH") || potentialDocType.StartsWith("RD") ||
                                 potentialDocType.StartsWith("WR") || potentialDocType.StartsWith("IC")) &&
                                int.TryParse(potentialMatch.Cells["TQUANT"].Value?.ToString(), out int potentialBalanceValue))
                            {
                                // Special handling for "IC" type
                                if (potentialDocType.StartsWith("IC") &&
                                    Math.Abs(potentialBalanceValue) == Math.Abs(balanceValue))
                                {
                                    hasOutgoingMovement = true;
                                    processedRows.Add(potentialMatch); // Mark as processed
                                    break;
                                }
                                else if (potentialBalanceValue == balanceValue)
                                {
                                    hasOutgoingMovement = true;
                                    processedRows.Add(potentialMatch); // Mark as processed
                                    break;
                                }
                            }
                        }
                        if (!hasOutgoingMovement)
                        {
                            currentStockRows.Add(row);
                        }
                        else
                        {
                            processedRows.Add(row); // Mark the current row as processed
                        }
                    }
                }





                foreach (var row in currentStockRows)
                {
                    if (row.Cells["DOCDES"].Value.ToString() == "קיזוז אוטומטי")
                    {
                        continue;
                    }
                    else
                    {
                        writer.WriteLine("<tr>");
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            string cellValue = cell.Value?.ToString() ?? string.Empty;
                            string cellClass = string.Empty;
                            if (cell.OwningColumn.Name == "TQUANT" && int.TryParse(cellValue, out int balanceValue))
                            {
                                if (balanceValue > 0)
                                {
                                    cellClass = "green";
                                }
                                else if (balanceValue == 0)
                                {
                                    cellClass = "zero";
                                }
                                else if (balanceValue < 0)
                                {
                                    cellClass = "negative";
                                }
                            }
                            writer.WriteLine($"<td class='{cellClass}'>{cellValue}</td>");
                        }
                        writer.WriteLine("</tr>");
                    }
                }
                writer.WriteLine("</table>");
                // Generate the existing stock movements table
                writer.WriteLine("<h2>Stock Movements</h2>");
                writer.WriteLine("<table id='stockTable'>");
                writer.WriteLine("<tr>");
                // Add table headers
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    bool isNumeric = column.Name == "TQUANT";
                    writer.WriteLine($"<th onclick='sortTable({column.Index}, {isNumeric.ToString().ToLower()})'>{column.HeaderText}</th>");
                }
                writer.WriteLine("</tr>");
                // Add table rows for stock movements
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.Cells["DOCDES"].Value.ToString() == "קיזוז אוטומטי")
                    {
                        continue;
                    }
                    else
                    {
                        writer.WriteLine("<tr>");
                        string rowDocType = row.Cells["LOGDOCNO"].Value?.ToString() ?? string.Empty;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            string cellValue = cell.Value?.ToString() ?? string.Empty;
                            string cellClass = string.Empty;
                            if (cell.OwningColumn.Name == "TQUANT" && int.TryParse(cellValue, out int balanceValue))
                            {
                                if (balanceValue > 0 && rowDocType.StartsWith("GR"))
                                {
                                    cellClass = "green";
                                }
                                else if (balanceValue == 0)
                                {
                                    cellClass = "zero";
                                }
                                else if (balanceValue > 0 && !rowDocType.StartsWith("GR") || balanceValue < 0)
                                {
                                    cellClass = "negative";
                                }
                            }
                            writer.WriteLine($"<td class='{cellClass}'>{cellValue}</td>");
                        }
                        writer.WriteLine("</tr>");
                    }
                }
                writer.WriteLine("</table>");
                writer.WriteLine("</body>");
                writer.WriteLine("</html>");
            }
        }
        private void btnPandatabaseSearch_Click(object sender, EventArgs e)
        {
            FrmPriorityPanDbSearch frmPriorityPanDbSearch = new FrmPriorityPanDbSearch();
            frmPriorityPanDbSearch.Show();
        }
        private async void btnDIGIAPI_Click(object sender, EventArgs e)
        {
            string apiUrl = "https://api.digikey.com/products/v4/search/keyword";
            string clientId = "1V0C9rxhmIcEf28EC6ADmF9avL74IDF0"; // Replace with your actual client ID
            string clientSecret = "bbNRuLqxaxjN87AQ"; // Replace with your actual client secret
            string keyword = txtbMFPN.Text; // Get the keyword from the txtbMFPN
            AppendLog("Getting access token...\n");
            string accessTokenReceived = string.Empty;
            try
            {
                accessTokenReceived = await GetAccessTokenAsync(clientId, clientSecret);
                AppendLog($"Access token obtained successfully: {accessTokenReceived}\n");
            }
            catch (Exception ex)
            {
                AppendLog($"Error obtaining access token: {ex.Message}\n");
                return;
            }
            var requestData = new
            {
                Keywords = keyword,
                Limit = 10,
                Offset = 0,
                FilterOptionsRequest = new
                {
                    ManufacturerFilter = new List<object>(),
                    CategoryFilter = new List<object>(),
                    StatusFilter = new List<object>(),
                    PackagingFilter = new List<object>(),
                    MarketPlaceFilter = "NoFilter",
                    SeriesFilter = new List<object>(),
                    MinimumQuantityAvailable = 0,
                    ParameterFilterRequest = new
                    {
                        CategoryFilter = new { Id = "string" },
                        ParameterFilters = new List<object>()
                    },
                    SearchOptions = new List<string> { }
                },
                SortOptions = new
                {
                    Field = "None",
                    SortOrder = "Ascending"
                }
            };
            var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessTokenReceived);
                client.DefaultRequestHeaders.Add("X-DIGIKEY-Client-Id", clientId);
                AppendLog("Sending search request...\n");
                AppendLog($"Request URL: {apiUrl}\n");
                AppendLog($"Request Data: {jsonRequest}\n");
                HttpResponseMessage response = null;
                try
                {
                    response = await client.PostAsync(apiUrl, content);
                    response.EnsureSuccessStatusCode();
                    AppendLog("Search request successful.\n");
                }
                catch (HttpRequestException ex)
                {
                    string errorContent = response != null ? await response.Content.ReadAsStringAsync() : "No response content";
                    AppendLog($"Error sending search request: {ex.Message}\n");
                    AppendLog($"Response Content: {errorContent}\n");
                    return;
                }
                string jsonResponse;
                try
                {
                    jsonResponse = await response.Content.ReadAsStringAsync();
                    AppendLog("Response received successfully.\n");
                    AppendLog($"JSON Response: {jsonResponse}\n"); // Log the JSON response contents
                }
                catch (Exception ex)
                {
                    AppendLog($"Error reading response: {ex.Message}\n");
                    return;
                }
                KeywordResponse keywordResponse;
                try
                {
                    keywordResponse = System.Text.Json.JsonSerializer.Deserialize<KeywordResponse>(jsonResponse);
                    AppendLog("Response deserialized successfully.\n");
                }
                catch (Exception ex)
                {
                    AppendLog($"Error deserializing response: {ex.Message}\n");
                    return;
                }
                // Map to simplified products
                var simplifiedProducts = keywordResponse.ExactMatches.Select(p => new
                {
                    Description = p.Description.ProductDescription,
                    Manufacturer = p.Manufacturer.Name
                }).ToList();
                // Log the contents of the simplified products list
                AppendLog($"Products Count: {simplifiedProducts.Count}\n");
                foreach (var product in simplifiedProducts)
                {
                    AppendLog($"Manufacturer: {product.Manufacturer}, Description: {product.Description}\n");
                    txtbDESC.Text = product.Description;
                    txtbMNF.Text = product.Manufacturer.ToUpper();
                }
            }
        }
        private async Task<string> GetAccessTokenAsync(string clientId, string clientSecret)
        {
            string tokenUrl = "https://api.digikey.com/v1/oauth2/token";
            var requestBody = new Dictionary<string, string>
    {
        { "client_id", clientId },
        { "client_secret", clientSecret },
        { "grant_type", "client_credentials" }
    };
            using (HttpClient client = new HttpClient())
            {
                var requestContent = new FormUrlEncodedContent(requestBody);
                HttpResponseMessage response = await client.PostAsync(tokenUrl, requestContent);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                var tokenResponse = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(responseBody);
                return tokenResponse.access_token;
            }
        }
        public class KeywordResponse
        {
            public List<Product> ExactMatches { get; set; }
        }
        public class Product
        {
            public Description Description { get; set; }
            public Manufacturer Manufacturer { get; set; }
        }
        public class Description
        {
            public string ProductDescription { get; set; }
            public string DetailedDescription { get; set; }
        }
        public class Manufacturer
        {
            public string Name { get; set; }
        }
        public class TokenResponse
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string token_type { get; set; }
        }
        private async void btnAVL_Click(object sender, EventArgs e)
        {
            string selectedPrefix = txtbPrefix.Text.Trim();
            var prefixExceptions = new List<string> { "Flr", "666", "400", "450", "500", "501", "550", "600", "650", "Main", "Outl", "Trn", "MRB" };
            // Check if the selected prefix is valid
            if (prefixExceptions.Contains(selectedPrefix))
            {
                MessageBox.Show($"The prefix '{selectedPrefix}' is not valid for AVL.", "Invalid Prefix", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Change the button text to include the prefix
            btnAVL.Text = $"{selectedPrefix} AVL";
            // Make the API call to fetch the data
            string apiUrl = $"{baseUrl}/PARTMNFONE?$filter=PARTNAME eq '{selectedPrefix}_*'";
            List<PartMnfOne> partMnfOnes = new List<PartMnfOne>();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));



                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");


                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<PartMnfOneApiResponse>(responseBody);
                    partMnfOnes = apiResponse.value;
                }
                catch (HttpRequestException ex)
                {
                    AppendLog($"Request error btnAVL_Click: {ex.Message}\n", Color.Red);
                    return;
                }
                catch (Exception ex)
                {
                    AppendLog($"An error occurred btnAVL_Click: {ex.Message}\n");
                    return;
                }
            }
            // Generate HTML report
            AppendLog($"Generating HTML report for {selectedPrefix} AVL\n");
            string _fileTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm");
            string filename = $"\\\\dbr1\\Data\\WareHouse\\2025\\WHsearcher\\{selectedPrefix}_AVLReport_{_fileTimeStamp}.html";
            List<PartMnfOne> orderedbyIPN = partMnfOnes.OrderBy(x => x.PARTNAME).ToList();
            GenerateHTMLFromPartMnfOneList(filename, orderedbyIPN, $"{selectedPrefix} AVL Report {_fileTimeStamp}");
            // Open the file in default browser
            var p = new Process();
            p.StartInfo = new ProcessStartInfo(filename)
            {
                UseShellExecute = true
            };
            p.Start();
        }
        //private void GenerateHTMLFromPartMnfOneList(string filename, List<PartMnfOne> partMnfOnes, string reportTitle)
        //{
        //    using (StreamWriter writer = new StreamWriter(filename))
        //    {
        //        writer.WriteLine("<html style='text-align:center;background-color:gray;color:white;'>");
        //        writer.WriteLine("<head>");
        //        writer.WriteLine("<title>AVL Report</title>");
        //        writer.WriteLine("<style>");
        //        writer.WriteLine("table { border-collapse: collapse; width: 100%; border: solid 1px; }");
        //        writer.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: center;}");
        //        writer.WriteLine("th { cursor: pointer; position: sticky; top: 0; background: black; z-index: 1; }");
        //        writer.WriteLine(".green { background-color: lightgreen; color: black; }");
        //        writer.WriteLine(".zero { background-color: indianred; color: white; }");
        //        writer.WriteLine(".negative { background-color: red; color: white; }");
        //        writer.WriteLine(".header-table td { font-size: 2em; font-weight: bold; }");
        //        writer.WriteLine("</style>");
        //        writer.WriteLine("<script>");
        //        writer.WriteLine("function filterTable() {");
        //        writer.WriteLine("  var input, filter, table, tr, td, i, j, txtValue;");
        //        writer.WriteLine("  input = document.getElementById('searchInput');");
        //        writer.WriteLine("  filter = input.value.toLowerCase();");
        //        writer.WriteLine("  table = document.getElementById('stockTable');");
        //        writer.WriteLine("  tr = table.getElementsByTagName('tr');");
        //        writer.WriteLine("  for (i = 1; i < tr.length; i++) {");
        //        writer.WriteLine("    tr[i].style.display = 'none';");
        //        writer.WriteLine("    td = tr[i].getElementsByTagName('td');");
        //        writer.WriteLine("    for (j = 0; j < td.length; j++) {");
        //        writer.WriteLine("      if (td[j]) {");
        //        writer.WriteLine("        txtValue = td[j].textContent || td[j].innerText;");
        //        writer.WriteLine("        if (txtValue.toLowerCase().indexOf(filter) > -1) {");
        //        writer.WriteLine("          tr[i].style.display = '';");
        //        writer.WriteLine("          break;");
        //        writer.WriteLine("        }");
        //        writer.WriteLine("      }");
        //        writer.WriteLine("    }");
        //        writer.WriteLine("  }");
        //        writer.WriteLine("}");
        //        writer.WriteLine("function clearSearch() {");
        //        writer.WriteLine("  document.getElementById('searchInput').value = '';");
        //        writer.WriteLine("  filterTable();");
        //        writer.WriteLine("}");
        //        writer.WriteLine("function sortTable(n, isNumeric) {");
        //        writer.WriteLine("  var table, rows, switching, i, x, y, shouldSwitch, dir, switchcount = 0;");
        //        writer.WriteLine("  table = document.getElementById('stockTable');");
        //        writer.WriteLine("  switching = true;");
        //        writer.WriteLine("  dir = 'asc';");
        //        writer.WriteLine("  while (switching) {");
        //        writer.WriteLine("    switching = false;");
        //        writer.WriteLine("    rows = table.rows;");
        //        writer.WriteLine("    for (i = 1; i < (rows.length - 1); i++) {");
        //        writer.WriteLine("      shouldSwitch = false;");
        //        writer.WriteLine("      x = rows[i].getElementsByTagName('TD')[n];");
        //        writer.WriteLine("      y = rows[i + 1].getElementsByTagName('TD')[n];");
        //        writer.WriteLine("      if (isNumeric) {");
        //        writer.WriteLine("        if (dir == 'asc') {");
        //        writer.WriteLine("          if (parseFloat(x.innerHTML) > parseFloat(y.innerHTML)) {");
        //        writer.WriteLine("            shouldSwitch = true;");
        //        writer.WriteLine("            break;");
        //        writer.WriteLine("          }");
        //        writer.WriteLine("        } else if (dir == 'desc') {");
        //        writer.WriteLine("          if (parseFloat(x.innerHTML) < parseFloat(y.innerHTML)) {");
        //        writer.WriteLine("            shouldSwitch = true;");
        //        writer.WriteLine("            break;");
        //        writer.WriteLine("          }");
        //        writer.WriteLine("        }");
        //        writer.WriteLine("      } else {");
        //        writer.WriteLine("        if (dir == 'asc') {");
        //        writer.WriteLine("          if (x.innerHTML.toLowerCase() > y.innerHTML.toLowerCase()) {");
        //        writer.WriteLine("            shouldSwitch = true;");
        //        writer.WriteLine("            break;");
        //        writer.WriteLine("          }");
        //        writer.WriteLine("        } else if (dir == 'desc') {");
        //        writer.WriteLine("          if (x.innerHTML.toLowerCase() < y.innerHTML.toLowerCase()) {");
        //        writer.WriteLine("            shouldSwitch = true;");
        //        writer.WriteLine("            break;");
        //        writer.WriteLine("          }");
        //        writer.WriteLine("        }");
        //        writer.WriteLine("      }");
        //        writer.WriteLine("    }");
        //        writer.WriteLine("    if (shouldSwitch) {");
        //        writer.WriteLine("      rows[i].parentNode.insertBefore(rows[i + 1], rows[i]);");
        //        writer.WriteLine("      switching = true;");
        //        writer.WriteLine("      switchcount ++;");
        //        writer.WriteLine("    } else {");
        //        writer.WriteLine("      if (switchcount == 0 && dir == 'asc') {");
        //        writer.WriteLine("        dir = 'desc';");
        //        writer.WriteLine("        switching = true;");
        //        writer.WriteLine("      }");
        //        writer.WriteLine("    }");
        //        writer.WriteLine("  }");
        //        writer.WriteLine("}");
        //        writer.WriteLine("</script>");
        //        writer.WriteLine("</head>");
        //        writer.WriteLine("<body>");
        //        writer.WriteLine($"<h1>{reportTitle}</h1>");
        //        writer.WriteLine($"<div>Displaying {partMnfOnes.Count} rows</div>");
        //        writer.WriteLine("<input type='text' id='searchInput' onkeyup='filterTable()' placeholder='Search for keywords..' style='margin-bottom: 10px;'>");
        //        writer.WriteLine("<button onclick='clearSearch()'>Clear</button>");
        //        writer.WriteLine("<table id='stockTable'>");
        //        writer.WriteLine("<tr>");
        //        writer.WriteLine("<th onclick='sortTable(0, false)'>IPN</th>");
        //        writer.WriteLine("<th onclick='sortTable(1, false)'>MFPN</th>");
        //        writer.WriteLine("<th onclick='sortTable(2, false)'>Description</th>");
        //        writer.WriteLine("<th onclick='sortTable(4, false)'>Manufacturer</th>");
        //        writer.WriteLine("</tr>");
        //        // Add table rows
        //        foreach (var partMnfOne in partMnfOnes)
        //        {
        //            writer.WriteLine("<tr>");
        //            writer.WriteLine($"<td>{partMnfOne.PARTNAME}</td>");
        //            writer.WriteLine($"<td>{partMnfOne.MNFPARTNAME}</td>");
        //            writer.WriteLine($"<td>{partMnfOne.PARTDES}</td>");
        //            writer.WriteLine($"<td>{partMnfOne.MNFDES}</td>");
        //            writer.WriteLine("</tr>");
        //        }
        //        writer.WriteLine("</table>");
        //        writer.WriteLine("</body>");
        //        writer.WriteLine("</html>");
        //    }
        //}

        private void GenerateHTMLFromPartMnfOneList(string filename, List<PartMnfOne> partMnfOnes, string reportTitle)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine("<html style='text-align:center;background-color:gray;color:white;'>");
                writer.WriteLine("<head>");
                writer.WriteLine("<meta charset='utf-8'>");
                writer.WriteLine("<title>AVL Report</title>");
                writer.WriteLine("<style>");
                writer.WriteLine("table { border-collapse: collapse; width: 100%; border: solid 1px; }");
                writer.WriteLine("th, td { border: 1px solid black; padding: 8px; text-align: center; }");
                writer.WriteLine("th { cursor: pointer; position: sticky; top: 0; background: black; z-index: 1; user-select: none; }");
                writer.WriteLine("th.asc::after { content: ' ▲'; }");
                writer.WriteLine("th.desc::after { content: ' ▼'; }");
                writer.WriteLine(".green { background-color: lightgreen; color: black; }");
                writer.WriteLine(".zero { background-color: indianred; color: white; }");
                writer.WriteLine(".negative { background-color: red; color: white; }");
                writer.WriteLine(".header-table td { font-size: 2em; font-weight: bold; }");
                writer.WriteLine("</style>");
                writer.WriteLine("<script>");
                writer.WriteLine("const collator = new Intl.Collator(undefined, { numeric: true, sensitivity: 'base' });");
                writer.WriteLine("let sortState = { col: -1, asc: true };");
                writer.WriteLine("let filterTimer = null;");
                writer.WriteLine("");
                writer.WriteLine("function debouncedFilter() {");
                writer.WriteLine("  clearTimeout(filterTimer);");
                writer.WriteLine("  filterTimer = setTimeout(filterTable, 150);");
                writer.WriteLine("}");
                writer.WriteLine("");
                writer.WriteLine("function filterTable() {");
                writer.WriteLine("  const filter = document.getElementById('searchInput').value.toLowerCase();");
                writer.WriteLine("  const tbody = document.getElementById('stockTable').tBodies[0];");
                writer.WriteLine("  const rows = tbody.rows;");
                writer.WriteLine("  for (let i = 0; i < rows.length; i++) {");
                writer.WriteLine("    const row = rows[i];");
                writer.WriteLine("    if (row._search === undefined) row._search = row.textContent.toLowerCase();");
                writer.WriteLine("    row.style.display = row._search.indexOf(filter) > -1 ? '' : 'none';");
                writer.WriteLine("  }");
                writer.WriteLine("}");
                writer.WriteLine("");
                writer.WriteLine("function clearSearch() {");
                writer.WriteLine("  document.getElementById('searchInput').value = '';");
                writer.WriteLine("  filterTable();");
                writer.WriteLine("}");
                writer.WriteLine("");
                writer.WriteLine("function sortTable(n, isNumeric) {");
                writer.WriteLine("  const table = document.getElementById('stockTable');");
                writer.WriteLine("  const tbody = table.tBodies[0];");
                writer.WriteLine("  const rows = Array.from(tbody.rows);");
                writer.WriteLine("  const asc = (sortState.col === n) ? !sortState.asc : true;");
                writer.WriteLine("  sortState = { col: n, asc };");
                writer.WriteLine("  const dir = asc ? 1 : -1;");
                writer.WriteLine("");
                writer.WriteLine("  table.querySelectorAll('th').forEach((th, idx) => {");
                writer.WriteLine("    th.classList.remove('asc', 'desc');");
                writer.WriteLine("    if (idx === n) th.classList.add(asc ? 'asc' : 'desc');");
                writer.WriteLine("  });");
                writer.WriteLine("");
                writer.WriteLine("  const mapped = rows.map(row => {");
                writer.WriteLine("    const raw = row.cells[n]?.textContent.trim() ?? '';");
                writer.WriteLine("    const key = isNumeric ? (raw === '' ? -Infinity : parseFloat(raw.replace(/,/g, ''))) : raw;");
                writer.WriteLine("    return { row, key };");
                writer.WriteLine("  });");
                writer.WriteLine("");
                writer.WriteLine("  if (isNumeric) {");
                writer.WriteLine("    mapped.sort((a, b) => (a.key - b.key) * dir);");
                writer.WriteLine("  } else {");
                writer.WriteLine("    mapped.sort((a, b) => collator.compare(a.key, b.key) * dir);");
                writer.WriteLine("  }");
                writer.WriteLine("");
                writer.WriteLine("  tbody.replaceChildren(...mapped.map(item => item.row));");
                writer.WriteLine("}");
                writer.WriteLine("</script>");
                writer.WriteLine("</head>");
                writer.WriteLine("<body>");
                writer.WriteLine($"<h1>{System.Net.WebUtility.HtmlEncode(reportTitle)}</h1>");
                writer.WriteLine($"<div>Displaying {partMnfOnes.Count} rows</div>");
                writer.WriteLine("<input type='text' id='searchInput' oninput='debouncedFilter()' placeholder='Search for keywords..' style='margin-bottom: 10px;'>");
                writer.WriteLine("<button onclick='clearSearch()'>Clear</button>");
                writer.WriteLine("<table id='stockTable'>");
                writer.WriteLine("<thead>");
                writer.WriteLine("<tr>");
                writer.WriteLine("<th onclick='sortTable(0, false)'>IPN</th>");
                writer.WriteLine("<th onclick='sortTable(1, false)'>MFPN</th>");
                writer.WriteLine("<th onclick='sortTable(2, false)'>Description</th>");
                writer.WriteLine("<th onclick='sortTable(3, false)'>Manufacturer</th>");
                writer.WriteLine("</tr>");
                writer.WriteLine("</thead>");
                writer.WriteLine("<tbody>");
                foreach (var partMnfOne in partMnfOnes)
                {
                    writer.WriteLine("<tr>");
                    writer.WriteLine($"<td>{System.Net.WebUtility.HtmlEncode(partMnfOne.PARTNAME)}</td>");
                    writer.WriteLine($"<td>{System.Net.WebUtility.HtmlEncode(partMnfOne.MNFPARTNAME)}</td>");
                    writer.WriteLine($"<td>{System.Net.WebUtility.HtmlEncode(partMnfOne.PARTDES)}</td>");
                    writer.WriteLine($"<td>{System.Net.WebUtility.HtmlEncode(partMnfOne.MNFDES)}</td>");
                    writer.WriteLine("</tr>");
                }
                writer.WriteLine("</tbody>");
                writer.WriteLine("</table>");
                writer.WriteLine("</body>");
                writer.WriteLine("</html>");
            }
        }
        public class PartMnfOneApiResponse
        {
            public List<PartMnfOne> value { get; set; }
        }
        public class PartMnfOne
        {
            public string PARTNAME { get; set; }
            public string MNFPARTNAME { get; set; }
            public string PARTDES { get; set; }
            public string MNFDES { get; set; }
        }
        private void txtbPrefix_TextChanged(object sender, EventArgs e)
        {
            string selectedPrefix = txtbPrefix.Text.Trim();
            var prefixExceptions = new List<string> { "Flr", "666", "400", "450", "500", "501", "550", "600", "650", "Main", "Outl", "Trn", "MRB" };
            // Check if the selected prefix is valid
            if (prefixExceptions.Contains(selectedPrefix))
            {
                btnAVL.Text = "AVL";
            }
            else
            {
                // Change the button text to include the prefix
                btnAVL.Text = $"{selectedPrefix} AVL";
            }
        }
        private async void btnSPLIT_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected in dataGridView2
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to split.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedRow = dataGridView2.SelectedRows[0];
            int originalQty = int.Parse(selectedRow.Cells["TQUANT"].Value.ToString());
            string docNo = selectedRow.Cells["LOGDOCNO"].Value.ToString();

            // Ensure the quantity is valid and the document type is not ROB, SH, or WR
            if (originalQty <= 0 || docNo.StartsWith("ROB") || docNo.StartsWith("SH") || docNo.StartsWith("WR"))
            {
                MessageBox.Show("Invalid selection. Ensure the quantity is greater than 0 and the document type is not ROB, SH, or WR.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create a procedurally generated window for user input
            Form splitForm = new Form
            {
                Text = "Split Quantity",
                Size = new Size(400, 250),
                StartPosition = FormStartPosition.CenterParent
            };

            System.Windows.Forms.Label lblQty = new System.Windows.Forms.Label { Text = "Enter quantity to split:", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter };
            TextBox txtQty = new TextBox { Dock = DockStyle.Top, TextAlign = HorizontalAlignment.Center };
            System.Windows.Forms.Label lblLeftoverQty = new System.Windows.Forms.Label { Text = "Leftover quantity:", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter };
            TextBox txtLeftoverQty = new TextBox { Dock = DockStyle.Top, TextAlign = HorizontalAlignment.Center, ReadOnly = true };
            System.Windows.Forms.Label lblPack = new System.Windows.Forms.Label { Text = "Select package for split:", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter };
            ComboBox cmbPack = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            System.Windows.Forms.Label lblLeftoverPack = new System.Windows.Forms.Label { Text = "Select package for leftovers:", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter };
            ComboBox cmbLeftoverPack = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            Button btnConfirm = new Button { Text = "Confirm", Dock = DockStyle.Bottom };

            // Populate the ComboBoxes with package options
            foreach (var item in cmbPackCode.Items)
            {
                cmbPack.Items.Add(item.ToString());
                cmbLeftoverPack.Items.Add(item.ToString());
            }
            cmbPack.SelectedItem = "BAG"; // Default to "Bag"
            cmbLeftoverPack.SelectedItem = selectedRow.Cells["PACKNAME"].Value.ToString();  // Default to "Bag"

            // Add controls to the form
            splitForm.Controls.Add(btnConfirm);
            splitForm.Controls.Add(cmbLeftoverPack);
            splitForm.Controls.Add(lblLeftoverPack);
            splitForm.Controls.Add(cmbPack);
            splitForm.Controls.Add(lblPack);
            splitForm.Controls.Add(txtLeftoverQty);
            splitForm.Controls.Add(lblLeftoverQty);
            splitForm.Controls.Add(txtQty);
            splitForm.Controls.Add(lblQty);

            // Set focus to txtQty when the form is shown
            splitForm.Shown += (s, args) => txtQty.Focus();

            // Disable non-numeric input in txtQty
            txtQty.KeyPress += (s, args) =>
            {
                if (!char.IsControl(args.KeyChar) && !char.IsDigit(args.KeyChar))
                {
                    args.Handled = true;
                }
            };

            // Update leftover quantity dynamically based on user input
            txtQty.TextChanged += (s, args) =>
            {
                if (int.TryParse(txtQty.Text, out int splitQty) && splitQty > 0 && splitQty < originalQty)
                {
                    txtLeftoverQty.Text = (originalQty - splitQty).ToString();
                }
                else
                {
                    txtLeftoverQty.Text = originalQty.ToString();
                }
            };

            // Allow pressing ENTER to confirm
            splitForm.KeyPreview = true;
            splitForm.KeyDown += (s, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    btnConfirm.PerformClick();
                    args.Handled = true;
                }
            };

            int splitQty = 0;
            string selectedPack = "BAG";
            string leftoverPack = selectedRow.Cells["PACKNAME"].Value.ToString();

            btnConfirm.Click += (s, args) =>
            {
                if (!int.TryParse(txtQty.Text, out splitQty) || splitQty <= 0 || splitQty >= originalQty)
                {
                    MessageBox.Show("Invalid quantity. Ensure it is a positive number less than the original quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtQty.Clear();
                    txtQty.Focus();
                    return;
                }
                selectedPack = cmbPack.SelectedItem.ToString();
                leftoverPack = cmbLeftoverPack.SelectedItem.ToString();

                // Confirm selected packages
                var result = MessageBox.Show($"Confirm selected packages?\nSplit Package: {selectedPack}\nLeftover Package: {leftoverPack}",
                    "Confirm Packages", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result == DialogResult.OK)
                {
                    splitForm.DialogResult = DialogResult.OK;
                    splitForm.Close();
                }
            };

            if (splitForm.ShowDialog() != DialogResult.OK)
            {
                return; // User canceled the operation
            }

            int leftoverQty = originalQty - splitQty;

            //var selectedRowDW1 = dataGridView1.SelectedRows[0]; // Use dataGridView1 instead of dataGridView2



            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("The parent item selection in the primary grid was lost. Please reselect the item and try again.", "Selection Lost", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //string partName = selectedRowDW1.Cells["PARTNAME"].Value.ToString();
            //string mnfPartName = selectedRowDW1.Cells["MNFPARTNAME"].Value.ToString();
            //string partDes = selectedRowDW1.Cells["PARTDES"].Value.ToString();

            var selectedRowDW1 = dataGridView1.SelectedRows[0];
            string partName = selectedRowDW1.Cells["PARTNAME"].Value?.ToString() ?? string.Empty;
            string mnfPartName = selectedRowDW1.Cells["MNFPARTNAME"].Value?.ToString() ?? string.Empty;
            string partDes = selectedRowDW1.Cells["PARTDES"].Value?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(partName))
            {
                MessageBox.Show("Selected part data is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }




            // Create the outgoing transaction for the original item
            TDocument outgoingTransaction = new TDocument
            {
                USERLOGIN = Environment.UserName,
                TYPE = "T",
                CURDATE = DateTimeOffset.UtcNow,
                WARHSNAME = cmbWarehouseList.SelectedItem.ToString().Substring(0, 3),
                BOOKNUM = "SPLIT",
                TOWARHSNAME = "Flr",
                TRANSORDER_T_SUBFORM = new List<TransOrder>
        {
            new TransOrder
            {
                PARTNAME = partName,
                QUANT = originalQty,
                PACKCODE = selectedRow.Cells["PACKNAME"].Value?.ToString() ?? "BAG",
                UNITNAME = "יח'"
            }
        }
            };
            await WarehouseService.TransfertDocumentAsync(outgoingTransaction, this, settings);

            // Create the first incoming transaction for the split quantity
            Document incomingTransactionSplit = new Document
            {
                USERLOGIN = Environment.UserName,
                TYPE = "P",
                CURDATE = DateTimeOffset.UtcNow,
                SUPNAME = "MFG",
                BOOKNUM = "MFG",
                TOWARHSNAME = cmbWarehouseList.SelectedItem.ToString().Substring(0, 3),
                TRANSORDER_P_SUBFORM = new List<TransOrder>
        {
            new TransOrder
            {
                PARTNAME = partName,
                QUANT = splitQty,
                PACKCODE = selectedPack,
                UNITNAME = "יח'"
            }
        }
            };
            await WarehouseService.InsertDocumentAsync(incomingTransactionSplit, this, settings);

            // Create the second incoming transaction for the leftover quantity
            Document incomingTransactionLeftover = new Document
            {
                USERLOGIN = Environment.UserName,
                TYPE = "P",
                CURDATE = DateTimeOffset.UtcNow,
                SUPNAME = "MFG",
                BOOKNUM = "MFG",
                TOWARHSNAME = cmbWarehouseList.SelectedItem.ToString().Substring(0, 3),
                TRANSORDER_P_SUBFORM = new List<TransOrder>
        {
            new TransOrder
            {
                PARTNAME = partName,
                QUANT = leftoverQty,
                PACKCODE = leftoverPack,
                UNITNAME = "יח'"
            }
        }
            };
            await WarehouseService.InsertDocumentAsync(incomingTransactionLeftover, this, settings);

            // Print stickers for both split and leftover items
            await PrintStickersForSplitItems(partName, mnfPartName, partDes, splitQty);

            Thread.Sleep(2000); // Optional delay between print jobs


            await PrintStickersForSplitItems(partName, mnfPartName, partDes, leftoverQty);


            string targetPartName = partName; // Replace with the actual partName value you want to select

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["PARTNAME"].Value?.ToString() == targetPartName)
                {
                    dataGridView1.ClearSelection(); // Clear any existing selection
                    row.Selected = true; // Select the matching row
                                         //dataGridView1.CurrentCell = row.Cells[0]; // Optionally set focus to the first cell of the row

                    int rowIndex = row.Index;
                    // Create a new DataGridViewCellEventArgs with the selected row index and a valid column index (e.g., 0)
                    var eventArgs = new DataGridViewCellEventArgs(0, rowIndex);

                    // Call the dataGridView1_CellClick method
                    dataGridView1_CellClick(dataGridView1, eventArgs);
                    break; // Exit the loop once the row is found
                }
            }

            MessageBox.Show("Split operation completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private async Task PrintStickersForSplitItems(string partName, string mnfPartName, string partDes, int qty)
        {
            try
            {
                // Retrieve MNFNAME using the API
                string mnfName = await GetManufacturerNameAsync(mnfPartName);

                if (string.IsNullOrEmpty(mnfName))
                {
                    MessageBox.Show($"Failed to retrieve manufacturer name for MNFPARTNAME: {mnfPartName}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create a PR_PART object for the item
                PR_PART part = new PR_PART
                {
                    PARTNAME = partName,
                    MNFPARTNAME = mnfPartName,
                    PARTDES = partDes,
                    MNFNAME = mnfName,
                    QTY = qty
                };

                // Call the printSticker method
                printSticker(part);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while printing stickers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<string> GetManufacturerNameAsync(string mnfPartName)
        {
            string url = $"{baseUrl}/PARTMNFONE?$filter=MNFPARTNAME eq '{mnfPartName}'";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Set the request headers
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));



                    string usedUser = ApiHelper.AuthenticateClient(client);
                    //AppendLog($"User used: {usedUser}\n");

                    // Make the HTTP GET request
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);

                    // Extract MNFNAME from the response
                    var part = apiResponse["value"]?.FirstOrDefault();
                    return part?["MNFNAME"]?.ToString();
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"Request error GetManufacturerNameAsync: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred GetManufacturerNameAsync: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
        }




        private void txtbUberAvlDecoder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string input = txtbUberAvlDecoder.Text;
                if (avlMfpns.Count == 0)
                {
                    MessageBox.Show("AVL not loaded or empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }




                var foundMfpns = avlMfpns
    .Where(mfpn => !string.IsNullOrWhiteSpace(mfpn) &&
                   input.IndexOf(mfpn, StringComparison.OrdinalIgnoreCase) >= 0)
    .ToList();


                if (foundMfpns.Count == 0)
                {
                    MessageBox.Show("No MFPN from AVL found in the scanned string.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else if (foundMfpns.Count == 1)
                {
                    // Only one found, proceed as before
                    txtbInputMFPN.Text = foundMfpns[0];
                    txtbInputMFPN.Focus();
                    txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), txtbUberAvlDecoder);
                    txtbUberAvlDecoder.Clear();
                }
                else
                {
                    // Multiple found, show selection dialog
                    using (Form selectionForm = new Form())
                    {
                        selectionForm.Text = "Select MFPN";
                        selectionForm.Size = new Size(400, 300);
                        selectionForm.StartPosition = FormStartPosition.CenterParent;
                        selectionForm.BackColor = Color.FromArgb(60, 60, 60);
                        selectionForm.ForeColor = Color.FromArgb(220, 220, 220);

                        ListBox listBox = new ListBox
                        {
                            Dock = DockStyle.Fill,
                            Font = new System.Drawing.Font("Segoe UI", 12),
                            BackColor = Color.FromArgb(50, 50, 50),
                            ForeColor = Color.FromArgb(220, 220, 220)
                        };
                        listBox.Items.AddRange(foundMfpns.ToArray());
                        listBox.DoubleClick += (s, args) => { selectionForm.DialogResult = DialogResult.OK; selectionForm.Close(); };

                        Button btnOk = new Button
                        {
                            Text = "OK",
                            Dock = DockStyle.Bottom,
                            DialogResult = DialogResult.OK
                        };
                        selectionForm.AcceptButton = btnOk;

                        selectionForm.Controls.Add(listBox);
                        selectionForm.Controls.Add(btnOk);

                        if (selectionForm.ShowDialog() == DialogResult.OK && listBox.SelectedItem != null)
                        {
                            txtbInputMFPN.Text = listBox.SelectedItem.ToString();
                            txtbInputMFPN.Focus();
                            txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), txtbUberAvlDecoder);
                            txtbUberAvlDecoder.Clear();
                        }
                    }
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtbUberAvlDecoder.Clear();
            }
        }



        private async void txtbUberAvlDecoder_Enter(object sender, EventArgs e)
        {
            string selectedPrefix = txtbPrefix.Text.Trim();
            if (!avlLoaded || lastAvlPrefix != selectedPrefix)
            {
                avlMfpns.Clear();
                var prefixExceptions = new List<string> { "Flr", "666", "400", "450", "500", "501", "550", "600", "650", "Main", "Outl", "Trn", "MRB" };
                if (prefixExceptions.Contains(selectedPrefix))
                {
                    MessageBox.Show($"The prefix '{selectedPrefix}' is not valid for AVL.", "Invalid Prefix", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    avlLoaded = false;
                    return;
                }
                string apiUrl = $"{baseUrl}/PARTMNFONE?$filter=PARTNAME eq '{selectedPrefix}_*'&$select= MNFPARTNAME";
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                        string usedUser = ApiHelper.AuthenticateClient(client);
                        //AppendLog($"User used: {usedUser}\n");




                        HttpResponseMessage response = await client.GetAsync(apiUrl);
                        response.EnsureSuccessStatusCode();
                        string responseBody = await response.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<PartMnfOneApiResponse>(responseBody);
                        foreach (var part in apiResponse.value)
                        {
                            if (!string.IsNullOrWhiteSpace(part.MNFPARTNAME))
                                avlMfpns.Add(part.MNFPARTNAME);
                        }
                        avlLoaded = true;
                        lastAvlPrefix = selectedPrefix;
                        AppendLog($"AVL loaded for prefix {selectedPrefix} ({avlMfpns.Count} MFPNs)\n", Color.Green);
                    }
                    catch (Exception ex)
                    {
                        AppendLog($"AVL load error: {ex.Message}\n", Color.Red);
                        avlLoaded = false;
                    }
                }
            }
        }
        public bool usedMouser = false;
        private async void txtbMouse_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lastUserInput = (TextBox)sender;
                string keyword = txtbMouse.Text.Trim();
                if (string.IsNullOrEmpty(keyword))
                    return;

                // Read MouserApiKey from settings
                string apiKey = settings?.GetType().GetProperty("MouserApiKey")?.GetValue(settings)?.ToString();
                if (string.IsNullOrEmpty(apiKey))
                {
                    MessageBox.Show("Mouser API key not found in settings.");
                    return;
                }

                AppendLog($"Querying Mouser API for: {keyword}\n");

                string url = $"https://api.mouser.com/api/v1/search/keyword?apiKey={apiKey}";
                var requestBody = new
                {
                    SearchByKeywordRequest = new
                    {
                        keyword = keyword,
                        records = 0,
                        startingRecord = 0,
                        searchOptions = "",
                        searchWithYourSignUpLanguage = false
                    }
                };

                try
                {
                    using (var client = new HttpClient())
                    {
                        var json = Newtonsoft.Json.JsonConvert.SerializeObject(requestBody);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync(url, content);
                        response.EnsureSuccessStatusCode();
                        var responseString = await response.Content.ReadAsStringAsync();

                        var jObj = Newtonsoft.Json.Linq.JObject.Parse(responseString);
                        var mfpn = jObj["SearchResults"]?["Parts"]?.FirstOrDefault()?["ManufacturerPartNumber"]?.ToString();

                        AppendLog($"Mouser data received \n");

                        if (!string.IsNullOrEmpty(mfpn))
                        {
                            txtbInputMFPN.Text = mfpn;
                            // Simulate Enter key press in txtbInputMFPN
                            //txtbInputMFPN.Focus();
                            //SendKeys.Send("{ENTER}");
                            usedMouser = true;

                            txtbInputMFPN_KeyDown(txtbInputMFPN, new KeyEventArgs(Keys.Enter), txtbMouse);
                            // Clear the Mouser input box

                        }
                        else
                        {
                            MessageBox.Show("Manufacturer Part Number not found in Mouser response.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error querying Mouser API: " + ex.Message);
                }

                txtbMouse.Clear();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtbMouse.Clear();

            }
        }



        //private async Task<bool> GetTheOpenPOforTheIPN()
        //{
        //    AppendLog("txtbInputQty_Enter triggered.");
        //    gpbxOpenPOs.Text = "OPEN Purchase Order(s) for IPN";
        //    if (string.IsNullOrEmpty(txtbInputIPN.Text))
        //    {
        //        AppendLog("txtbInputIPN is empty. Exiting.");

        //        return false;
        //    }

        //    if (!rbtFTK.Checked)
        //    {
        //        AppendLog("rbtFTK is not checked. Exiting.");
        //        return false;
        //    }

        //    AppendLog($"txtbInputIPN: {txtbInputIPN.Text}, rbtFTK checked: {rbtFTK.Checked}");

        //    string partName = txtbInputIPN.Text;
        //    string safePartName = partName.Replace("'", "''"); // escape quotes for OData

        //    string url = $"https://p.priority-connect.online/odata/Priority/tabzad51.ini/a020522/LOGPART?$filter=PARTNAME eq '{safePartName}'&$select=PARTNAME&$expand=OPENPARTPORDERS_SUBFORM($select=ORDNAME,TBALANCE)";
        //    AppendLog($"Request URL: {url}");

        //    using (HttpClient client = new HttpClient())
        //    {
        //        try
        //        {
        //            var sw = System.Diagnostics.Stopwatch.StartNew();

        //            AppendLog("Setting headers and authenticating...");
        //            client.DefaultRequestHeaders.Accept.Clear();
        //            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //            string usedUser = ApiHelper.AuthenticateClient(client);
        //            AppendLog($"Authenticated user: {usedUser}");

        //            AppendLog("Sending GET request...");
        //            HttpResponseMessage response = await client.GetAsync(url);
        //            AppendLog($"Response received. Status code: {response.StatusCode}");

        //            response.EnsureSuccessStatusCode();

        //            string responseBody = await response.Content.ReadAsStringAsync();
        //            AppendLog($"Response body length: {responseBody.Length}");

        //            var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
        //            AppendLog("JSON deserialized.");

        //            var part = apiResponse["value"]?.FirstOrDefault();
        //            if (part == null)
        //            {
        //                AppendLog("No parts returned from API.");
        //                return false;
        //            }

        //            var poList = part["OPENPARTPORDERS_SUBFORM"]?
        //                .Select(po => new
        //                {
        //                    OrdName = po["ORDNAME"]?.ToString(),
        //                    Balance = po["TBALANCE"]?.ToString()
        //                })
        //                .Where(po => !string.IsNullOrEmpty(po.OrdName))
        //                .ToList();

        //            // clear previous display
        //            flpOpenPOs.Controls.Clear();

        //            if (poList != null && poList.Any())
        //            {
        //                AppendLog($"Found {poList.Count} open POs.");
        //                gpbxOpenPOs.Text = "OPEN Purchase Order(s) for " + partName;
        //                foreach (var po in poList)
        //                {
        //                    string cbText = $"{po.OrdName} (Qty: {po.Balance ?? "0"})";
        //                    AppendLog("Adding checkbox: " + cbText);

        //                    CheckBox cb = new CheckBox
        //                    {
        //                        Text = cbText,
        //                        AutoSize = true,
        //                        Tag = po
        //                    };

        //                    flpOpenPOs.Controls.Add(cb);
        //                }

        //                // if only one PO → auto-check
        //                if (poList.Count == 1 && flpOpenPOs.Controls[0] is CheckBox onlyCb)
        //                {
        //                    onlyCb.Checked = true;
        //                    AppendLog("Single PO found → auto-checked.");
        //                }
        //                else
        //                {

        //                    AppendLog("Multiple POs found → user selection required.");

        //                }
        //            }
        //            else
        //            {
        //                AppendLog($"❌ No open POs found for {partName} ❌", Color.Red);
        //            }

        //            // stop stopwatch and update ping textbox
        //            sw.Stop();
        //            txtbPing.Text = $"{sw.ElapsedMilliseconds} ms";
        //            AppendLog($"Request + processing took {sw.ElapsedMilliseconds} ms.");
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            AppendLog($"Request error: {ex.Message}");
        //            MessageBox.Show($"Request error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //        catch (Exception ex)
        //        {
        //            AppendLog($"Unexpected error: {ex.Message}");
        //            MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }

        //    return true;
        //}


        private async Task<bool> GetTheOpenPOforTheIPN()
        {
            AppendLog("txtbInputQty_Enter triggered.");
            gpbxOpenPOs.Text = "OPEN Purchase Order(s) for IPN";

            if (string.IsNullOrEmpty(txtbInputIPN.Text))
            {
                AppendLog("txtbInputIPN is empty. Exiting.");
                return false;
            }

            if (!rbtFTK.Checked)
            {
                AppendLog("rbtFTK is not checked. Exiting.");
                return false;
            }

            AppendLog($"txtbInputIPN: {txtbInputIPN.Text}, rbtFTK checked: {rbtFTK.Checked}");

            string partName = txtbInputIPN.Text;
            string safePartName = partName.Replace("'", "''"); // escape quotes for OData

            // Added KLINE to $select
            string url = $"https://p.priority-connect.online/odata/Priority/tabzad51.ini/a020522/LOGPART?$filter=PARTNAME eq '{safePartName}'&$select=PARTNAME&$expand=OPENPARTPORDERS_SUBFORM($select=ORDNAME,TBALANCE,KLINE)";
            AppendLog($"Request URL: {url}");

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();

                    AppendLog("Setting headers and authenticating...");
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string usedUser = ApiHelper.AuthenticateClient(client);
                    AppendLog($"Authenticated user: {usedUser}");

                    AppendLog("Sending GET request...");
                    HttpResponseMessage response = await client.GetAsync(url);
                    AppendLog($"Response received. Status code: {response.StatusCode}");

                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();
                    AppendLog($"Response body length: {responseBody.Length}");

                    var apiResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
                    AppendLog("JSON deserialized.");

                    var part = apiResponse["value"]?.FirstOrDefault();
                    if (part == null)
                    {
                        AppendLog("No parts returned from API.");
                        return false;
                    }

                    // Extracted KLINE along with OrdName and Balance
                    var poList = part["OPENPARTPORDERS_SUBFORM"]?
                        .Select(po => new
                        {
                            OrdName = po["ORDNAME"]?.ToString(),
                            Balance = po["TBALANCE"]?.ToString(),
                            OLINE = po["KLINE"] != null ? Convert.ToInt32(po["KLINE"]) : 0
                        })
                        .Where(po => !string.IsNullOrEmpty(po.OrdName))
                        .ToList();

                    // Clear previous display
                    flpOpenPOs.Controls.Clear();

                    if (poList != null && poList.Any())
                    {
                        AppendLog($"Found {poList.Count} open PO line(s).");
                        gpbxOpenPOs.Text = "OPEN Purchase Order(s) for " + partName;

                        foreach (var po in poList)
                        {
                            // Include Line number in text label
                            string cbText = $"{po.OrdName}  (Qty: {po.Balance ?? "0"})";  //[ORDI {po.ORDI}]
                            AppendLog("Adding checkbox: " + cbText);

                            System.Windows.Forms.CheckBox cb = new System.Windows.Forms.CheckBox
                            {
                                Text = cbText,
                                AutoSize = true,
                                Tag = po
                            };

                            flpOpenPOs.Controls.Add(cb);
                        }

                        // If only one PO line → auto-check
                        if (poList.Count == 1 && flpOpenPOs.Controls[0] is System.Windows.Forms.CheckBox onlyCb)
                        {
                            onlyCb.Checked = true;
                            AppendLog("Single PO line found → auto-checked.");
                        }
                        else
                        {
                            AppendLog("Multiple PO lines found → user selection required.");
                        }
                    }
                    else
                    {
                        AppendLog($"❌ No open POs found for {partName} ❌", Color.Red);
                    }

                    sw.Stop();
                    txtbPing.Text = $"{sw.ElapsedMilliseconds} ms";
                    AppendLog($"Request + processing took {sw.ElapsedMilliseconds} ms.");
                }
                catch (HttpRequestException ex)
                {
                    AppendLog($"Request error: {ex.Message}");
                    MessageBox.Show($"Request error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    AppendLog($"Unexpected error: {ex.Message}");
                    MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return true;
        }




        private void txtbInputQty_Enter(object sender, EventArgs e)
        {

        }

        private async void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header clicks or invalid row indexes
            if (e.RowIndex < 0) return;

            var row = dataGridView2.Rows[e.RowIndex];

            // 1. Check if row is already enriched (e.g. PACKNAME or BOOKNUM already filled)
            var existingPack = row.Cells["PACKNAME"]?.Value?.ToString();
            var existingBookNum = row.Cells["BOOKNUM"]?.Value?.ToString();
            if (!string.IsNullOrWhiteSpace(existingPack) || !string.IsNullOrWhiteSpace(existingBookNum))
            {
                return; // Already enriched, no need to waste an API call
            }

            string docNo = row.Cells["LOGDOCNO"]?.Value?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(docNo)) return;

            // Grab the active PARTNAME from dataGridView1's current selection
            string partName = dataGridView1.CurrentRow?.Cells["PARTNAME"]?.Value?.ToString()?.Trim() ?? "";

            try
            {
                // Indicate loading visually in the clicked row
                row.Cells["PACKNAME"].Value = "...";

                // 2. Resolve target endpoint based on document prefix
                var config = GetDocTypeEndpoint(docNo);

                // 3. Construct tight single-document OData query
                string filterExpr = $"{config.KeyField} eq '{Uri.EscapeDataString(docNo)}'";

                string expandClause = !string.IsNullOrEmpty(config.SubformName) && !string.IsNullOrEmpty(partName)
                    ? $"&$expand={config.SubformName}($filter=PARTNAME eq '{Uri.EscapeDataString(partName)}';$select=PARTNAME,TQUANT,PACKCODE{(config.EntitySet == "SERIAL" ? ",CURDATE" : "")})"
                    : "";

                string selectClause = $"&$select={config.KeyField},{(config.EntitySet == "AFORM" ? "CURDATE" : "UDATE")}{(config.HasBookNum ? ",BOOKNUM" : "")}";
                string url = $"{baseUrl}/{config.EntitySet}?$filter={filterExpr}{expandClause}{selectClause}";

                // 4. Execute single API call using your pooled client
                string responseBody = await ExecuteWithPooledClientAsync(async client =>
                {
                    using var response = await client.GetAsync(url);
                    if (!response.IsSuccessStatusCode) return null;
                    return await response.Content.ReadAsStringAsync();
                });

                if (string.IsNullOrEmpty(responseBody))
                {
                    row.Cells["PACKNAME"].Value = "";
                    return;
                }

                var json = JObject.Parse(responseBody);
                var docItem = (json["value"] as JArray)?.FirstOrDefault();
                if (docItem == null)
                {
                    row.Cells["PACKNAME"].Value = "";
                    return;
                }

                // 5. Parse returned metadata
                string uDate = config.EntitySet == "AFORM"
                    ? docItem["CURDATE"]?.ToString()
                    : docItem["UDATE"]?.ToString();

                string bookNum = config.HasBookNum ? docItem["BOOKNUM"]?.ToString() : "";
                string packCode = "";

                // Match the specific subform line by PARTNAME and Quantity
                if (!string.IsNullOrEmpty(config.SubformName) && docItem[config.SubformName] is JArray lines)
                {
                    int targetQty = 0;
                    if (row.Cells["TQUANT"]?.Value != null)
                    {
                        int.TryParse(row.Cells["TQUANT"].Value.ToString(), out targetQty);
                    }

                    // Match by PARTNAME and preferably by TQUANT if multiple lines exist
                    var matchingLine = lines.FirstOrDefault(l =>
                        l["PARTNAME"]?.ToString() == partName &&
                        (targetQty == 0 || (int?)(l["TQUANT"]) == targetQty))
                        ?? lines.FirstOrDefault(l => l["PARTNAME"]?.ToString() == partName);

                    if (matchingLine != null)
                    {
                        packCode = matchingLine["PACKCODE"]?.ToString() ?? "";

                        if (config.EntitySet == "SERIAL")
                        {
                            var curDateStr = matchingLine["CURDATE"]?.ToString();
                            if (DateTime.TryParse(curDateStr, out DateTime curDate))
                            {
                                uDate = curDate.Date.AddDays(1).AddSeconds(-1).ToString("yyyy-MM-dd HH:mm");
                            }
                            else
                            {
                                uDate = curDateStr;
                            }
                        }
                    }
                }

                // 6. Update row cells
                if (!string.IsNullOrWhiteSpace(uDate))
                {
                    row.Cells["UDATE"].Value = uDate;
                }
                row.Cells["BOOKNUM"].Value = bookNum;
                row.Cells["PACKNAME"].Value = packCode;

                // Visual feedback that row is fully hydrated
                //row.DefaultCellStyle.BackColor = Color.FromArgb(245, 250, 245);
            }
            catch (Exception ex)
            {
                row.Cells["PACKNAME"].Value = "";
                AppendLog($"Error enriching row {docNo}: {ex.Message}", Color.Red);
            }
        }

        private void dgvINSTOCKONLY_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the row index is valid
            {
                // Get the selected row from dataGridView2
                var selectedRow2 = dgvINSTOCKONLY.Rows[e.RowIndex];
                // Get the selected row from dataGridView1
                var selectedRow1 = dataGridView1.CurrentRow;
                if (selectedRow1 != null)
                {
                    // Extract values from the selected row's cells in dataGridView1
                    string partName = selectedRow1.Cells["PARTNAME"].Value.ToString();
                    string mfpn = selectedRow1.Cells["MNFPARTNAME"].Value.ToString();
                    string partDes = selectedRow1.Cells["PARTDES"].Value.ToString();
                    // Extract the balance value from the selected row's cell in dataGridView2
                    int balance = int.Parse(selectedRow2.Cells["TQUANT"].Value.ToString());
                    // Create a PR_PART object with the extracted data
                    PR_PART part = new PR_PART
                    {
                        PARTNAME = partName,
                        MNFPARTNAME = mfpn,
                        PARTDES = partDes,
                        QTY = balance
                    };
                    string originalDtime = selectedRow2.Cells["UDATE"].Value?.ToString();

                    // Use IsNullOrWhiteSpace to catch null, "", and " "
                    if (!string.IsNullOrWhiteSpace(originalDtime))
                    {
                        printStickerDuplicate(part, originalDtime);
                        //MessageBox.Show(originalDtime);
                    }
                    else
                    {
                        MessageBox.Show("Wait for the DATE to load");
                    }

                }
            }
        }
    }
    // Create a simple model to hold the pair
    public class ApiCredential
    {
        public string Name { get; set; }
        public string Base64Value { get; set; }
    }
}
