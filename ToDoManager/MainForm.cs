using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ToDoManager.Models;
using ToDoManager.Services;

namespace ToDoManager {
    /// <summary>
    /// メインのToDo管理フォーム
    /// </summary>
    public partial class MainForm : Form {
        #region フィールド・定数
        private readonly TodoService FService = new TodoService();

        private const string C_FileName = "todos.xml";
        private string FSelectedFilePath = string.Empty;

        public MainForm() {
            InitializeComponent();
            FCmbPriority.DataSource = Enum.GetValues(typeof(PriorityEnum));

            UpdateList();
        }
        #endregion

        #region UI操作
        /// <summary>
        /// ToDoリストを更新し、Todo件数をステータスバーに反映する
        /// </summary>
        private void UpdateList() {
            var wSearchedList = FService.SearchItems(FTxtSearch.Text);

            FLstItems.Items.Clear();
            foreach (var wItem in wSearchedList) FLstItems.Items.Add(wItem);

            UpdateItemDetail(FLstItems.SelectedItem as TodoItem);
            FTodoCountStatusLabel.Text = $"全件数: {wSearchedList.Count} 件 / 未完了: {wSearchedList.Count(x => !x.IsCompleted)} 件";
        }

        /// <summary>
        /// ToDoアイテムの詳細をMainForm右側のフィールドに反映する
        /// </summary>
        /// <param name="vItem">表示するToDoアイテム</param>
        private void UpdateItemDetail(TodoItem vItem) {
            if (vItem == null) {
                FTxtTitle.Text = string.Empty;
                FTxtContent.Text = string.Empty;
                FDtpDueDate.Value = DateTime.Today;
                FChkDone.Checked = false;
                FCmbPriority.SelectedItem = PriorityEnum.中;
                return;
            }

            FTxtTitle.Text = vItem.Title;
            FTxtContent.Text = vItem.Content;
            FDtpDueDate.Value = vItem.DueDate;
            FChkDone.Checked = vItem.IsCompleted;
            FCmbPriority.SelectedItem = vItem.Priority;
        }
        #endregion

        #region ToDo操作
        /// <summary>
        /// 追加アイテムを処理
        /// </summary>
        private void AddItem() => ShowEditDialogAndSaveItem(new TodoItem());

        /// <summary>
        /// アイテムを編集
        /// </summary>
        private void EditItem() {
            if (!(FLstItems.SelectedItem is TodoItem wSelected)) return;

            ShowEditDialogAndSaveItem(wSelected);
        }

        /// <summary>
        /// 編集ダイアログを表示。アイテムを保存し、一覧を更新
        /// </summary>
        /// <param name="vItem">編集するToDoアイテム</param>
        private void ShowEditDialogAndSaveItem(TodoItem vItem) {
            using (var wForm = new TodoEditForm(vItem)) {
                if (wForm.ShowDialog() != DialogResult.OK) return;
                try {
                    FService.AddOrUpdate(wForm.Item);
                    UpdateList();
                } catch (ArgumentException wEx) {
                    MessageBox.Show(this, wEx.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                } catch (Exception wEx) {
                    MessageBox.Show(this, $"保存に失敗しました：{wEx.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 読込や保存時に使用したファイルパスを記憶する。
        /// </summary>
        /// <param name="vFilePath">記憶するファイルパス</param>
        private void RememberFilePath(string vFilePath) {
            FSelectedFilePath = vFilePath;
        }

        /// <summary>
        /// エクスプローラーを開き、保存するファイルパスを取得する
        /// </summary>
        /// <returns>保存するファイルパス</returns>
        private string GetSaveFilePath() {
            using (var wSaveFileDialog = new SaveFileDialog()) {
                wSaveFileDialog.Title = "保存するファイル名を入力してください";
                wSaveFileDialog.Filter = "XMLファイル(*.xml)|*.xml|JSONファイル(*.json)|*.json";

                if (string.IsNullOrEmpty(FSelectedFilePath)) {
                    wSaveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    wSaveFileDialog.FileName = C_FileName;
                } else {
                    wSaveFileDialog.InitialDirectory = Path.GetDirectoryName(FSelectedFilePath);
                    wSaveFileDialog.FileName = Path.GetFileName(FSelectedFilePath);
                }

                if (wSaveFileDialog.ShowDialog() != DialogResult.OK) return null;

                return wSaveFileDialog.FileName;
            }
        }

        /// <summary>
        /// エクスプローラーを開き、読み込むファイルパスを取得する
        /// </summary>
        /// <returns>読み込むファイルパス</returns>
        private string GetLoadFilePath() {
            using (var wLoadFileDialog = new OpenFileDialog()) {
                wLoadFileDialog.Title = "読み込むToDoファイルを選択してください";
                wLoadFileDialog.Filter = "ToDoファイル(*.xml;*.json)|*.xml;*.json|XMLファイル(*.xml)|*.xml|JSONファイル(*.json)|*.json";
                wLoadFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;

                if (wLoadFileDialog.ShowDialog() != DialogResult.OK) return null;

                return wLoadFileDialog.FileName;
            }
        }

        /// <summary>
        /// アイテムを削除
        /// </summary>
        private void DeleteItem() {
            if (!(FLstItems.SelectedItem is TodoItem wSelected)) return;

            var wResult = MessageBox.Show(this, $"「{wSelected.Title}」を削除しますか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (wResult != DialogResult.Yes) return;

            FService.Delete(wSelected.Id);
            UpdateList();
        }
        #endregion

        #region イベントハンドラ
        private void FBtnAdd_Click(object sender, EventArgs e) => AddItem();
        private void FBtnEdit_Click(object sender, EventArgs e) => EditItem();
        private void FBtnDelete_Click(object sender, EventArgs e) => DeleteItem();
        private void FBtnSave_Click(object sender, EventArgs e) {
            var wFilePath = GetSaveFilePath();
            if (wFilePath == null) return;

            try {
                FService.Export(wFilePath);
                RememberFilePath(wFilePath);
                MessageBox.Show(this, "データを保存しました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception wEx) when (wEx is ArgumentException || wEx is NotSupportedException) {
                MessageBox.Show(this, wEx.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } catch (Exception wEx) {
                MessageBox.Show(this, $"保存に失敗しました：{wEx.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FBtnLoad_Click(object sender, EventArgs e) {
            var wFilePath = GetLoadFilePath();
            if (wFilePath == null) return;

            try {
                FService.Import(wFilePath);
                RememberFilePath(wFilePath);
                UpdateList();
                MessageBox.Show(this, "データを読み込みました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception wEx) when (wEx is ArgumentException || wEx is NotSupportedException ||
                                            wEx is FileNotFoundException || wEx is InvalidDataException) {
                MessageBox.Show(this, wEx.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } catch (Exception wEx) {
                MessageBox.Show(this, $"読込に失敗しました：{wEx.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FTxtSearch_TextChanged(object sender, EventArgs e) => UpdateList();
        private void FLstItems_SelectedIndexChanged(object sender, EventArgs e) => UpdateItemDetail(FLstItems.SelectedItem as TodoItem);
        private void SortByDueDateToolStripMenuItem_Click(object sender, EventArgs e) {
            FService.SortByDueDate();
            UpdateList();
        }
        private void SortByAddedOrderToolStripMenuItem_Click(object sender, EventArgs e) {
            FService.SortByAddedOrder();
            UpdateList();
        }
        #endregion
    }
}