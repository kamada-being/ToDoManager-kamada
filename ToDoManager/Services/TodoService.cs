using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using ToDoManager.Models;

namespace ToDoManager.Services {
    /// <summary>
    /// ToDoアイテムの管理や永続化を行うサービスクラス
    /// </summary>
    public class TodoService {
        #region フィールド・定数
        private List<TodoItem> FItems = new List<TodoItem>();
        private int FNextId = 1;
        public const int C_MinTitleLength = 1;
        public const int C_MaxTitleLength = 20;
        public const int C_MaxContentLength = 150;
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TodoService() {
        }

        #region メソッド
        /// <summary>
        /// ToDoアイテムの一覧を取得する
        /// </summary>
        /// <returns>登録されているToDoアイテムの読み取り専用リスト</returns>
        public IReadOnlyList<TodoItem> GetItems() => FItems;

        /// <summary>
        /// 新しいToDoアイテムをコレクションに追加
        /// </summary>
        /// <param name="vItem">ToDoアイテム</param>
        private void Add(TodoItem vItem) {
            vItem.Id = FNextId++;
            FItems.Add(vItem);
        }

        /// <summary>
        /// 既存のToDoアイテムの内容を更新
        /// </summary>
        /// <param name="vItem">ToDoアイテム</param>
        private void Update(TodoItem vItem) {
            var wExisting = FItems.FirstOrDefault(x => x.Id == vItem.Id);
            if (wExisting == null) throw new InvalidOperationException("更新対象のToDoが存在しません。");

            wExisting.Title = vItem.Title;
            wExisting.Content = vItem.Content;
            wExisting.DueDate = vItem.DueDate;
            wExisting.IsCompleted = vItem.IsCompleted;
            wExisting.Priority = vItem.Priority;
        }

        /// <summary>
        /// ToDoアイテムを追加または更新
        /// </summary>
        /// <param name="vItem">追加または更新するToDoアイテム</param>
        public void AddOrUpdate(TodoItem vItem) {
            if (vItem == null) throw new ArgumentNullException(nameof(vItem));

            if (vItem.Id == 0) {
                Add(vItem);
            } else {
                Update(vItem);
            }
        }

        /// <summary>
        /// ToDoアイテムを削除
        /// </summary>
        /// <param name="vId">削除するToDoアイテムのID</param>
        public void Delete(int vId) => FItems.RemoveAll(x => x.Id == vId);

        /// <summary>
        /// ToDoアイテムの入力内容を検証する
        /// </summary>
        /// <param name="vItem">検証対象のToDoアイテム</param>
        public static void Validate(TodoItem vItem) {
            if (string.IsNullOrWhiteSpace(vItem?.Title) || vItem.Title.Length > C_MaxTitleLength)
                throw new ArgumentException($"タイトルは{C_MinTitleLength}文字以上、{C_MaxTitleLength}文字以内で入力してください。");

            if (vItem.Content?.Length > C_MaxContentLength)
                throw new ArgumentException($"内容は{C_MaxContentLength}文字以下で入力してください。");
        }

        /// <summary>
        /// 取得する拡張子（XMLまたはJSON）に応じて保存する
        /// </summary>
        /// <param name="vFilePath">保存するファイルのパス名</param>
        public void Export(string vFilePath) {
            if (string.IsNullOrWhiteSpace(vFilePath)) throw new ArgumentException("保存先のファイルパスを指定してください。");

            switch (Path.GetExtension(vFilePath).ToLower()) {
                case ".xml":
                    var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
                    using (var wWriter = new StreamWriter(vFilePath)) wSerializer.Serialize(wWriter, FItems);
                    break;

                case ".json":
                    string wJson = JsonConvert.SerializeObject(FItems, Formatting.Indented);
                    File.WriteAllText(vFilePath, wJson);
                    break;

                default:
                    throw new NotSupportedException("対応していないファイル形式です。");
            }
        }

        /// <summary>
        /// 取得する拡張子（XMLまたはJSON）に応じて読み込む
        /// </summary>
        /// <param name="vFilePath">読み込むファイルのパス名</param>
        public void Import(string vFilePath) {
            if (string.IsNullOrWhiteSpace(vFilePath) || !File.Exists(vFilePath)) throw new ArgumentException("読込先のファイルパスを指定してください。");

            switch (Path.GetExtension(vFilePath).ToLower()) {
                case ".xml":
                    var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
                    using (var wStreamReader = new StreamReader(vFilePath)) {
                        FItems = (List<TodoItem>)wSerializer.Deserialize(wStreamReader);
                    }
                    break;

                case ".json":
                    string wJson = File.ReadAllText(vFilePath);
                    FItems = JsonConvert.DeserializeObject<List<TodoItem>>(wJson) ?? new List<TodoItem>();
                    break;

                default:
                    throw new NotSupportedException("対応していないファイル形式です。");
            }
            FNextId = FItems.Any() ? FItems.Max(x => x.Id) + 1 : 1;
        }

        /// <summary>
        /// 期限順にソート
        /// </summary>
        public void SortByDueDate() {
            FItems = FItems.OrderBy(x => x.DueDate).ToList();
        }

        /// <summary>
        /// 追加順にソート
        /// </summary>
        public void SortByAddedOrder() {
            FItems = FItems.OrderBy(x => x.Id).ToList();
        }

        /// <summary>
        /// 検索窓の文字列に部分一致したタイトルまたは内容を持つアイテムを検索する
        /// </summary>
        /// <param name="vKeyword">検索窓の文字列</param>
        /// <returns>検索条件に一致するToDoアイテムの読み取り専用リスト</returns>
        public IReadOnlyList<TodoItem> SearchItems(string vKeyword) {
            var wKeyword = vKeyword?.Trim();
            if (string.IsNullOrWhiteSpace(wKeyword)) return FItems;

            return FItems.Where(x => (x.Title?.IndexOf(wKeyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                     (x.Content?.IndexOf(wKeyword, StringComparison.OrdinalIgnoreCase) >= 0))
                .ToList();
        }
        #endregion
    }
}