using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Newtonsoft.Json;
using ToDoManager.Models;

namespace ToDoManager.Services {
    /// <summary>
    /// ToDoデータの保存・読込を抽象化するインターフェース
    /// </summary>
    public interface ITodoStorage {
        /// <summary>
        /// 指定されたファイルパスにTodoアイテムの一覧を保存する
        /// </summary>
        /// <param name="vFilePath">保存先のファイルパス</param>
        /// <param name="vItems">保存するTodoItemのリスト</param>
        void Save(string vFilePath, IReadOnlyList<TodoItem> vItems);

        /// <summary>
        /// 指定されたファイルパスから、Todoアイテムの一覧を読み込む
        /// </summary>
        /// <param name="vFilePath">読込先のファイルパス</param>
        /// <returns>読み込んだTodoアイテムのリスト</returns>
        List<TodoItem> Load(string vFilePath);
    }

    /// <summary>
    /// XML形式での保存・読込を行うクラス
    /// </summary>
    public class XmlTodoStorage : ITodoStorage {
        /// <inheritdoc />
        public void Save(string vFilePath, IReadOnlyList<TodoItem> vItems) {
            var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
            using (var wWriter = new StreamWriter(vFilePath)) wSerializer.Serialize(wWriter, vItems);
        }

        /// <inheritdoc />
        public List<TodoItem> Load(string vFilePath) {
            var wSerializer = new XmlSerializer(typeof(List<TodoItem>));
            try {
                using (var wStreamReader = new StreamReader(vFilePath)) {
                    return (List<TodoItem>)wSerializer.Deserialize(wStreamReader) ?? new List<TodoItem>();
                }
            } catch (InvalidOperationException wEx) {
                throw new InvalidDataException("XMLファイルの形式が不正です。", wEx);
            }
        }
    }

    /// <summary>
    /// JSON形式での保存・読込を行うクラス
    /// </summary>
    public class JsonTodoStorage : ITodoStorage {
        /// <inheritdoc />
        public void Save(string vFilePath, IReadOnlyList<TodoItem> vItems) {
            string wJson = JsonConvert.SerializeObject(vItems, Formatting.Indented);
            File.WriteAllText(vFilePath, wJson);
        }

        /// <inheritdoc />
        public List<TodoItem> Load(string vFilePath) {
            string wJson = File.ReadAllText(vFilePath);
            try {
                return JsonConvert.DeserializeObject<List<TodoItem>>(wJson) ?? new List<TodoItem>();
            } catch (JsonException wEx) {
                throw new InvalidDataException("JSONファイルの形式が不正です。", wEx);
            }
        }
    }
}