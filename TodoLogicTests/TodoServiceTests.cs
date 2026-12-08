using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ToDoManager.Models;
using ToDoManager.Services;

namespace ToDoManagerTests {
    /// <summary>
    /// TodoServiceの単体テストクラス
    /// </summary>
    [TestFixture]
    public class TodoServiceTests {
        #region ヘルパーメソッド
        /// <summary>
        /// デフォルトのTodoItemを生成する（優先度は未設定）
        /// </summary>
        private TodoItem CreateDefaultItem() =>
            new TodoItem {
                Title = "Test",
                Content = "TestContent",
                DueDate = DateTime.Today,
                IsCompleted = false
            };
        #endregion

        #region 正常系
        /// <summary>
        /// AddOrUpdateで新規アイテムが追加されること
        /// </summary>
        [Test]
        public void AddOrUpdate_ToDoの追加_ToDoが追加される() {
            var wService = new TodoService();
            var wItem = CreateDefaultItem();
            wService.AddOrUpdate(wItem);
            var wItems = wService.GetItems().ToList();
            Assert.That(wItems.Count, Is.EqualTo(1));
            Assert.That(wItems[0].Title, Is.EqualTo("Test"));
        }

        /// <summary>
        /// AddOrUpdateで既存アイテムが更新されること
        /// </summary>
        [Test]
        public void AddOrUpdate_ToDoの更新_ToDoが更新される() {
            var wService = new TodoService();
            var wItem = CreateDefaultItem();
            wService.AddOrUpdate(wItem);
            wItem.Title = "Updated";
            wService.AddOrUpdate(wItem);
            var wItems = wService.GetItems().ToList();
            Assert.That(wItems.Count, Is.EqualTo(1));
            Assert.That(wItems[0].Title, Is.EqualTo("Updated"));
        }

        /// <summary>
        /// AddOrUpdateで新規アイテムの優先度が正しく反映されること
        /// </summary>
        /// <param name="vPriority">新規アイテムの優先度</param>
        [TestCase(PriorityEnum.中)]
        [TestCase(PriorityEnum.高)]
        [TestCase(PriorityEnum.低)]
        public void AddOrUpdate_ToDoの追加_優先度が正しく反映される(PriorityEnum vPriority) {
            var wService = new TodoService();
            
            var wItem = CreateDefaultItem();
            wItem.Priority = vPriority;
            wService.AddOrUpdate(wItem);

            var wItems = wService.GetItems();
            Assert.That(wItems[0].Priority, Is.EqualTo(vPriority));
        }

        /// <summary>
        /// AddOrUpdateで既存アイテムの優先度の更新が正しく反映されること
        /// </summary>
        /// <param name="vPriority">更新する優先度</param>
        [TestCase(PriorityEnum.中)]
        [TestCase(PriorityEnum.高)]
        [TestCase(PriorityEnum.低)]
        public void AddOrUpdate_ToDoの更新_優先度が正しく反映される(PriorityEnum vPriority) {
            var wService = new TodoService();

            var wItem = CreateDefaultItem();
            wService.AddOrUpdate(wItem);
            Assert.That(wService.GetItems()[0].Priority, Is.EqualTo(PriorityEnum.中));

            var wUpdateItem = new TodoItem { Id = wItem.Id, Title = wItem.Title, Priority = vPriority };
            wService.AddOrUpdate(wUpdateItem);
            Assert.That(wService.GetItems()[0].Priority, Is.EqualTo(vPriority));
        }

        /// <summary>
        /// Deleteで指定したIDのアイテムのみが削除されること
        /// </summary>
        [Test]
        public void Delete_ToDoの削除_指定したIDのアイテムのみが削除される() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            var wItem2 = CreateDefaultItem();

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            var wItemsBeforeDelete = wService.GetItems().ToList();

            Assert.That(wItemsBeforeDelete[0].Id, Is.EqualTo(wItem1.Id));
            Assert.That(wItemsBeforeDelete[1].Id, Is.EqualTo(wItem2.Id));

            wService.Delete(wItem1.Id);

            var wItemsAfterDelete = wService.GetItems().ToList();
            Assert.That(wItemsAfterDelete.Count, Is.EqualTo(1));
            Assert.That(wItemsAfterDelete[0].Id, Is.EqualTo(wItem2.Id));
        }

        /// <summary>
        /// Deleteで存在しないIDを指定した場合、例外が発生せずに何も削除されないこと
        /// </summary>
        [Test]
        public void Delete_存在しないIDの削除_例外が発生せずに何も削除されない() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            var wItem2 = CreateDefaultItem();

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);
            
            var wItemsBeforeDelete = wService.GetItems().ToList();
            Assert.That(wItemsBeforeDelete.Count, Is.EqualTo(2));
            Assert.That(() => wService.Delete(999), Throws.Nothing);
            
            var wItemsAfterDelete = wService.GetItems().ToList();
            Assert.That(wItemsAfterDelete.Count, Is.EqualTo(2));
        }

        /// <summary>
        /// SortByDueDateで期限順にソートされること
        /// </summary>
        [Test]
        public void SortByDueDate_期限順ソート_期限順にソートされる() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";
            wItem1.DueDate = DateTime.Today.AddDays(1);

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";
            wItem2.DueDate = DateTime.Today;

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            wService.SortByDueDate();
            var wItems = wService.GetItems().ToList();

            Assert.That(wItems[0].Title, Is.EqualTo("Test2"));
            Assert.That(wItems[1].Title, Is.EqualTo("Test1"));
        }

        /// <summary>
        /// SortByAddedOrderで追加順にソートされること
        /// </summary>
        [Test]
        public void SortByAddedOrder_追加順ソート_追加順にソートされる() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";
            wItem1.DueDate = DateTime.Today.AddDays(1);

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";
            wItem2.DueDate = DateTime.Today;

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            wService.SortByAddedOrder();
            var wItems = wService.GetItems().ToList();

            Assert.That(wItems[0].Title, Is.EqualTo("Test1"));
            Assert.That(wItems[1].Title, Is.EqualTo("Test2"));
        }

        /// <summary>
        /// Validateでタイトルが最大文字数の場合に例外が発生しないこと
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_タイトルが最大文字数_例外が発生しない() {
            var wItem = CreateDefaultItem();
            wItem.Title = new string('あ', TodoService.C_MaxTitleLength);
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateでタイトルが最低文字数の場合に例外が発生しないこと
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_タイトルが最低文字数_例外が発生しない() {
            var wItem = CreateDefaultItem();
            wItem.Title = new string('あ', TodoService.C_MinTitleLength);
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateで前後の空白を含むタイトルはトリムせず許容されていること
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_タイトルの前後が空白_例外が発生しない() {
            var wCorrectTitle = " Test ";
            var wItem = CreateDefaultItem();
            wItem.Title = wCorrectTitle;
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
            Assert.That(wItem.Title, Is.EqualTo(wCorrectTitle));
        }

        /// <summary>
        /// Validateで内容が最大文字数の場合に例外が発生しないこと
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_内容が最大文字数_例外が発生しない() {
            var wItem = CreateDefaultItem();
            wItem.Content = new string('あ', TodoService.C_MaxContentLength);
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateで内容が空文字の場合に例外が発生しないこと
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_内容が空文字_例外が発生しない() {
            var wItem = CreateDefaultItem();
            wItem.Content = string.Empty;
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// Validateで内容がnullの場合に例外が発生しないこと
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_内容がnull_例外が発生しない() {
            var wItem = CreateDefaultItem();
            wItem.Content = null;
            Assert.That(() => TodoService.Validate(wItem), Throws.Nothing);
        }

        /// <summary>
        /// SearchItemsでタイトルに部分一致するアイテムのみのリストが返ること
        /// </summary>
        [Test]
        public void SearchItems_タイトルに部分一致する場合_一致するアイテムのみのリストが返る() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            Assert.That(wService.SearchItems("Test").Count, Is.EqualTo(2));

            var wResult = wService.SearchItems("1");
            Assert.That(wResult.Count, Is.EqualTo(1));
            Assert.That(wResult[0].Title, Is.EqualTo("Test1"));
        }

        /// <summary>
        /// SearchItemsで内容に部分一致するアイテムのみのリストが返ること
        /// </summary>
        [Test]
        public void SearchItems_内容に部分一致する場合_一致するアイテムのみのリストが返る() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Content = "Content1";

            var wItem2 = CreateDefaultItem();
            wItem2.Content = "Content2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            Assert.That(wService.SearchItems("Content").Count, Is.EqualTo(2));

            var wResult = wService.SearchItems("1");
            Assert.That(wResult.Count, Is.EqualTo(1));
            Assert.That(wResult[0].Content, Is.EqualTo("Content1"));
        }

        /// <summary>
        /// SearchItemsでタイトルと内容の両方に部分一致する場合、同じアイテムが重複することなく1件のみ返ること
        /// </summary>
        [Test]
        public void SearchItems_タイトルと内容に部分一致する場合_一致するアイテムのみのリストが返る() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";
            wItem1.Content = "Content1";

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";
            wItem2.Content = "Content2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            var wResult = wService.SearchItems("1");
            Assert.That(wResult.Count, Is.EqualTo(1));
            Assert.That(wResult[0].Title, Is.EqualTo("Test1"));
            Assert.That(wResult[0].Content, Is.EqualTo("Content1"));
        }

        /// <summary>
        /// SearchItemsで大文字・小文字が異なるキーワードで検索した場合、区別されずに一致するアイテムのみのリストが返ること
        /// </summary>
        [Test]
        public void SearchItems_大文字小文字が異なるキーワードの場合_区別されずに一致するアイテムが返る() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "test1";

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "test2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            var wResult1 = wService.SearchItems("TEST");
            Assert.That(wResult1.Count, Is.EqualTo(2));
        }

        /// <summary>
        /// SearchItemsで検索キーワードの前後に空白があってもトリムされて一致すること
        /// </summary>
        /// <param name="vKeyword">検索するタイトル名</param>
        [TestCase(" Test1 ")]
        [TestCase("　Test1　")]
        public void SearchItems_検索キーワードの前後に空白がある場合_トリムされて一致するアイテムが返る(string vKeyword) {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            var wResult = wService.SearchItems(vKeyword);
            Assert.That(wResult.Count, Is.EqualTo(1));
            Assert.That(wResult[0].Title, Is.EqualTo("Test1"));
        }

        /// <summary>
        /// SearchItemsでキーワードが未入力または空白の場合、全てのアイテムが返ること
        /// </summary>
        /// <param name="vKeyword">検索するキーワード</param>
        [TestCase("")]
        [TestCase(null)]
        [TestCase(" ")]
        [TestCase("　")]
        [TestCase("\t\t")]
        public void SearchItems_キーワードが空文字の場合_全てのアイテムが返る(string vKeyword) {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            var wResult = wService.SearchItems(vKeyword);
            Assert.That(wResult.Count, Is.EqualTo(2));
        }

        /// <summary>
        /// SearchItemsで一致するアイテムがない場合、空のリストが返ること
        /// </summary>
        [Test]
        public void SearchItems_一致するアイテムがない場合_空のリストが返る() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            var wResult = wService.SearchItems("NoMatch");
            Assert.That(wResult.Count, Is.EqualTo(0));
        }

        /// <summary>
        /// タイトルにnullのデータがある場合でも、SearchItemsで例外が発生せずに検索できること
        /// </summary>
        [Test]
        public void SearchItems_タイトルにnullのデータがある場合_例外が発生せずに検索できる() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = null;

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            Assert.That(() => wService.SearchItems("2"), Throws.Nothing);
            Assert.That(wService.SearchItems("2").Count, Is.EqualTo(1));
        }

        /// <summary>
        /// 内容にnullのデータがある場合でも、SearchItemsで例外が発生せずに検索できること
        /// </summary>
        [Test]
        public void SearchItems_内容にnullのデータがある場合_例外が発生せずに検索できる() {
            var wService = new TodoService();
            var wItem1 = CreateDefaultItem();
            wItem1.Title = "Test1";
            wItem1.Content = null;

            var wItem2 = CreateDefaultItem();
            wItem2.Title = "Test2";
            wItem2.Content = "Content2";

            wService.AddOrUpdate(wItem1);
            wService.AddOrUpdate(wItem2);

            Assert.That(() => wService.SearchItems("Content"), Throws.Nothing);
            Assert.That(wService.SearchItems("Content").Count, Is.EqualTo(1));
        }
        #endregion

        #region 異常系

        /// <summary>
        /// AddOrUpdateの値がnullの場合、ArgumentNullExceptionが発生すること
        /// </summary>
        [Test]
        public void AddOrUpdate_値がnullの場合_ArgumentNullExceptionが発生する() {
            var wService = new TodoService();
            TodoItem wItem = null;
            Assert.That(() => wService.AddOrUpdate(wItem), Throws.TypeOf<ArgumentNullException>());
        }

        /// <summary>
        /// AddOrUpdateの値が存在しないIDの場合、InvalidOperationExceptionが発生すること
        /// </summary>
        [Test]
        public void AddOrUpdate_値が存在しないIDの場合_InvalidOperationExceptionが発生する() {
            var wService = new TodoService();
            var wItem = CreateDefaultItem();
            wItem.Id = 999;

            Assert.That(() => wService.AddOrUpdate(wItem), Throws.TypeOf<InvalidOperationException>());
        }

        /// <summary>
        /// Validateでタイトルが未入力または空白のみの場合にArgumentExceptionが発生すること
        /// </summary>
        /// <param name="vInvalidTitle">未入力または空白のみのタイトル</param>
        [TestCase("")]
        [TestCase(null)]
        [TestCase(" ")]
        [TestCase("　")]
        [TestCase("\t\t")]
        public void Validate_ToDoの検証_タイトルが未入力または空白のみ_ArgumentExceptionが発生する(string vInvalidTitle) {
            var wItem = CreateDefaultItem();
            wItem.Title = vInvalidTitle;

            Assert.That(() => TodoService.Validate(wItem), Throws.TypeOf<ArgumentException>());
        }

        /// <summary>
        /// Validateでタイトルが最大文字数を超える場合にArgumentExceptionが発生すること
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_タイトルが最大文字数超過_ArgumentExceptionが発生する() {
            var wItem = CreateDefaultItem();
            wItem.Title = new string('あ', TodoService.C_MaxTitleLength + 1);

            Assert.That(() => TodoService.Validate(wItem), Throws.TypeOf<ArgumentException>());
        }

        /// <summary>
        /// Validateで内容が最大文字数を超える場合にArgumentExceptionが発生すること
        /// </summary>
        [Test]
        public void Validate_ToDoの検証_内容が最大文字数超過_ArgumentExceptionが発生する() {
            var wItem = CreateDefaultItem();
            wItem.Content = new string('あ', TodoService.C_MaxContentLength + 1);

            Assert.That(() => TodoService.Validate(wItem), Throws.TypeOf<ArgumentException>());
        }
        #endregion

        #region 読込・保存の単体テスト（セットアップとクリーンアップ）
        private string FTempDirectory;

        /// <summary>
        /// テスト用の一時ディレクトリを作成する
        /// </summary>
        [SetUp]
        public void SetUp() {
            FTempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(FTempDirectory);
        }

        /// <summary>
        /// テスト用の一時ディレクトリを削除する
        /// </summary>
        [TearDown]
        public void TearDown() {
            if (Directory.Exists(FTempDirectory)) {
                Directory.Delete(FTempDirectory, true);
            }
        }
        #endregion

        #region 読込・保存の単体テスト（正常系）
        /// <summary>
        /// XMLまたはJSON形式で保存と読込を行い、タイトル・内容・期限・完了状態・優先度が欠損なく復元されること
        /// </summary>
        /// <param name="vFileName">保存するファイル名</param>
        [TestCase("test.xml")]
        [TestCase("test.json")]
        [TestCase("test.XML")]
        [TestCase("test.JSON")]
        public void ExportAndImport_XMLまたはJSON形式で保存と読込_データが復元される(string vFileName) {
            var wFilePath = Path.Combine(FTempDirectory, vFileName);
            var wSaveService = new TodoService();

            var wItem = new TodoItem {
                Title = "XMLテスト",
                Content = "XML形式で保存と読込のテスト",
                DueDate = DateTime.Today,
                IsCompleted = true,
                Priority = PriorityEnum.高
            };

            wSaveService.AddOrUpdate(wItem);

            wSaveService.Export(wFilePath);
            Assert.That(File.Exists(wFilePath), Is.True);

            var wLoadService = new TodoService();
            wLoadService.Import(wFilePath);

            var wLoadedItems = wLoadService.GetItems();
            Assert.That(wLoadedItems.Count, Is.EqualTo(1));
            Assert.That(wLoadedItems[0].Title, Is.EqualTo("XMLテスト"));
            Assert.That(wLoadedItems[0].Content, Is.EqualTo("XML形式で保存と読込のテスト"));
            Assert.That(wLoadedItems[0].DueDate, Is.EqualTo(DateTime.Today));
            Assert.That(wLoadedItems[0].IsCompleted, Is.True);
            Assert.That(wLoadedItems[0].Priority, Is.EqualTo(PriorityEnum.高));
        }

        /// <summary>
        /// Exportで保存しImportで読込後に新規アイテムを追加した場合、既存アイテムの最大IDと重複せずに採番されること
        /// </summary>
        [Test]
        public void ExportAndImport_読込後に新規アイテムを追加_既存アイテムの最大IDと重複せずに採番される() {
            var wFilePath = Path.Combine(FTempDirectory, "test.xml");
            var wSaveService = new TodoService();

            var wItem1 = CreateDefaultItem();
            var wItem2 = CreateDefaultItem();

            wSaveService.AddOrUpdate(wItem1);
            wSaveService.AddOrUpdate(wItem2);
            Assert.That(wItem1.Id, Is.EqualTo(1));
            Assert.That(wItem2.Id, Is.EqualTo(2));

            wSaveService.Delete(wItem1.Id);
            wSaveService.Export(wFilePath);

            var wLoadService = new TodoService();
            wLoadService.Import(wFilePath);

            var wItem3 = CreateDefaultItem();
            wLoadService.AddOrUpdate(wItem3);

            Assert.That(wItem3.Id, Is.EqualTo(3));
        }

        /// <summary>
        /// Jsonファイルの中身が空またはnullとだけ書いてある場合に、例外が発生せず0件になること
        /// </summary>
        /// <param name="vText">ファイルに書き込む内容</param>
        [TestCase("")]
        [TestCase("null")]
        public void Import_JSONファイルの中身が空またはnullとだけ書いてある場合_例外が発生せず0件になる(string vText) {
            var wFilePath = Path.Combine(FTempDirectory, "Test.json");
            File.WriteAllText(wFilePath, vText);

            var wLoadService = new TodoService();
            
            Assert.That(() => wLoadService.Import(wFilePath), Throws.Nothing);
            Assert.That(wLoadService.GetItems().Count, Is.EqualTo(0));
        }
        #endregion

        #region 読込・保存の単体テスト（異常系）
        /// <summary>
        /// Importでファイル名が空文字または空白の場合、ArgumentExceptionが発生すること
        /// </summary>
        /// <param name="vFileName">読み込むファイル名</param>
        [TestCase("")]
        [TestCase(null)]
        [TestCase(" ")]
        [TestCase("　")]
        [TestCase("\t\t")]
        public void Import_指定したファイル名が空文字または空白の場合_ArgumentExceptionが発生する(string vFileName) {
            var wLoadService = new TodoService();
            Assert.That(() => wLoadService.Import(vFileName), Throws.TypeOf<ArgumentException>());
        }

        /// <summary>
        /// Importで読込先のファイルが存在しない場合、FileNotFoundExceptionが発生すること
        /// </summary>
        [Test]
        public void Import_読込先のファイルが存在しない場合_FileNotFoundExceptionが発生する() {
            var wFilePath = Path.Combine(FTempDirectory, "nonexistent.xml");

            var wLoadService = new TodoService();
            Assert.That(() => wLoadService.Import(wFilePath), Throws.TypeOf<FileNotFoundException>());
        }

        /// <summary>
        /// Importで不正な形式のXMLまたはJSONファイルの読込を行い、InvalidDataExceptionが発生すること
        /// </summary>
        /// <param name="vFileName">読み込むファイル名</param>
        /// <param name="vInvalidContent">ファイルに書き込む内容</param>
        [TestCase("broken.xml", "<broken>")]
        [TestCase("broken.json", "{ invalid json")]
        public void Import_不正なXMLまたはJSON形式のファイルを読込_InvalidDataExceptionが発生する(string vFileName, string vInvalidContent) {
            var wFilePath = Path.Combine(FTempDirectory, vFileName);
            File.WriteAllText(wFilePath, vInvalidContent);

            var wLoadService = new TodoService();
            Assert.That(() => wLoadService.Import(wFilePath), Throws.TypeOf<InvalidDataException>());
        }
        /// <summary>
        /// Importで不正な拡張子(.txtまたは拡張子なし）のファイルの読込を行い、NotSupportedExceptionが発生すること
        /// </summary>
        /// <param name="vFileName">読み込むファイル名</param>
        [TestCase("test.txt")]
        [TestCase("test")]
        public void Import_不正な拡張子のファイルを読込_NotSupportedExceptionが発生する(string vFileName) {
            var wFilePath = Path.Combine(FTempDirectory, vFileName);
            File.WriteAllText(wFilePath, "dummy");

            var wLoadService = new TodoService();
            Assert.That(() => wLoadService.Import(wFilePath), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Exportでファイル名が空文字または空白の場合、ArgumentExceptionが発生すること
        /// </summary>
        /// <param name="vFileName">保存するファイル名</param>
        [TestCase("")]
        [TestCase(null)]
        [TestCase(" ")]
        [TestCase("　")]
        [TestCase("\t\t")]
        public void Export_指定したファイル名が空文字または空白の場合_ArgumentExceptionが発生する(string vFileName) {
            var wSaveService = new TodoService();
            Assert.That(() => wSaveService.Export(vFileName), Throws.TypeOf<ArgumentException>());
        }

        /// <summary>
        /// Exportで不正な拡張子のファイルの保存を行い、NotSupportedExceptionが発生すること
        /// </summary>
        /// <param name="vFileName">保存するファイル名</param>
        [TestCase("test.txt")]
        [TestCase("test")]
        public void Export_不正な拡張子のファイルを保存_NotSupportedExceptionが発生する(string vFileName) {
            var wFilePath = Path.Combine(FTempDirectory, vFileName);

            var wSaveService = new TodoService();
            Assert.That(() => wSaveService.Export(wFilePath), Throws.TypeOf<NotSupportedException>());
        }
        #endregion
    }
}