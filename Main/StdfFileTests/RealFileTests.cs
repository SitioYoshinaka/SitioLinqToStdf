// Copyright (c) 2026 SHORIKEISOUKEN Co.,Ltd. All rights reserved.
// This source is subject to the Microsoft Public License.
// See http://www.microsoft.com/resources/sharedsource/licensingbasics/sharedsourcelicenses.mspx.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LinqToStdf;
using LinqToStdf.Records;
using LinqToStdf.Records.V4;

namespace StdfFileTests
{
    /// <summary>
    /// 実際にダウンロードしたSTDFファイルを使った読み込みテスト。
    /// テストデータはライセンス上の理由からリポジトリに含めていない（.gitignoreで除外）。
    /// テストを実行する前に、TestData/README.md の手順に従って手作業でダウンロード・配置すること。
    /// ファイルが未配置の場合、各テストは失敗ではなくInconclusiveとして報告される。
    /// </summary>
    [TestClass]
    public class RealFileTests
    {
        static string TestDataDir([CallerFilePath] string sourceFilePath = "")
        {
            return Path.Combine(Path.GetDirectoryName(sourceFilePath), "TestData");
        }

        static readonly ConcurrentDictionary<string, IReadOnlyList<StdfRecord>> _Cache = new ConcurrentDictionary<string, IReadOnlyList<StdfRecord>>();

        static IReadOnlyList<StdfRecord> LoadRecords(string relativePath)
        {
            var fullPath = Path.Combine(TestDataDir(), relativePath);
            if (!File.Exists(fullPath))
            {
                Assert.Inconclusive(
                    $"テストデータが見つかりません: {fullPath}{Environment.NewLine}" +
                    "Main/StdfFileTests/TestData/README.md の手順に従って手作業で配置してください。");
            }
            return _Cache.GetOrAdd(relativePath, _ =>
            {
                var file = new StdfFile(fullPath);
                return (IReadOnlyList<StdfRecord>)file.GetRecordsEnumerable().ToList();
            });
        }

        static Dictionary<string, int> CountByType(IReadOnlyList<StdfRecord> records)
        {
            return records.GroupBy(r => r.GetType().Name).ToDictionary(g => g.Key, g => g.Count());
        }

        static void AssertRecordTypeCounts(IReadOnlyList<StdfRecord> records, Dictionary<string, int> expected)
        {
            var actual = CountByType(records);
            foreach (var kv in expected)
            {
                Assert.IsTrue(actual.TryGetValue(kv.Key, out var actualCount), $"{kv.Key} が読み込まれていません");
                Assert.AreEqual(kv.Value, actualCount, $"{kv.Key} の件数が一致しません");
            }
            //期待していないレコード種別が混在していないことも確認する
            CollectionAssert.AreEquivalent(expected.Keys.ToList(), actual.Keys.ToList(), "レコード種別の集合が一致しません");
        }

        public static IEnumerable<object[]> AllTestFiles
        {
            get
            {
                yield return new object[] { "pystdf/demofile.stdf" };
                yield return new object[] { "pystdf/lot2.stdf" };
                yield return new object[] { "pystdf/lot3.stdf" };
                yield return new object[] { "semi-ate/test.stdf" };
            }
        }

        [TestMethod]
        [DynamicData(nameof(AllTestFiles))]
        public void CanReadAllRecordsWithoutError(string relativePath)
        {
            var records = LoadRecords(relativePath);

            Assert.IsGreaterThan(2, records.Count, "レコードが十分に読み込まれていません");
            Assert.IsInstanceOfType(records[0], typeof(StartOfStreamRecord), "先頭はStartOfStreamRecordであるべき");
            Assert.IsInstanceOfType(records[records.Count - 1], typeof(EndOfStreamRecord), "末尾はEndOfStreamRecordであるべき");
        }

        [TestMethod]
        public void Demofile_RecordTypeCounts_AreExpected()
        {
            AssertRecordTypeCounts(LoadRecords("pystdf/demofile.stdf"), new Dictionary<string, int>
            {
                ["StartOfStreamRecord"] = 1,
                ["EndOfStreamRecord"] = 1,
                ["Far"] = 1,
                ["Mir"] = 1,
                ["Sdr"] = 1,
                ["Wir"] = 1,
                ["Wrr"] = 1,
                ["Wcr"] = 1,
                ["Pcr"] = 1,
                ["Mrr"] = 1,
                ["Pir"] = 1619,
                ["Prr"] = 1619,
                ["Ptr"] = 54123,
                ["Gdr"] = 810,
                ["Bps"] = 809,
                ["Eps"] = 701,
                ["Tsr"] = 179,
                ["Sbr"] = 11,
                ["Hbr"] = 11,
            });
        }

        [TestMethod]
        public void Lot2_RecordTypeCounts_AreExpected()
        {
            AssertRecordTypeCounts(LoadRecords("pystdf/lot2.stdf"), new Dictionary<string, int>
            {
                ["StartOfStreamRecord"] = 1,
                ["EndOfStreamRecord"] = 1,
                ["Far"] = 1,
                ["Mir"] = 1,
                ["Sdr"] = 1,
                ["Wir"] = 1,
                ["Wrr"] = 1,
                ["Wcr"] = 1,
                ["Pcr"] = 1,
                ["Mrr"] = 1,
                ["Pir"] = 1569,
                ["Prr"] = 1569,
                ["Ptr"] = 52403,
                ["Gdr"] = 785,
                ["Bps"] = 784,
                ["Eps"] = 703,
                ["Tsr"] = 179,
                ["Sbr"] = 10,
                ["Hbr"] = 10,
            });
        }

        [TestMethod]
        public void Lot3_RecordTypeCounts_AreExpected()
        {
            AssertRecordTypeCounts(LoadRecords("pystdf/lot3.stdf"), new Dictionary<string, int>
            {
                ["StartOfStreamRecord"] = 1,
                ["EndOfStreamRecord"] = 1,
                ["Far"] = 1,
                ["Mir"] = 1,
                ["Sdr"] = 1,
                ["Wir"] = 1,
                ["Wrr"] = 1,
                ["Wcr"] = 1,
                ["Pcr"] = 1,
                ["Mrr"] = 1,
                ["Pir"] = 1619,
                ["Prr"] = 1619,
                ["Ptr"] = 54123,
                ["Gdr"] = 810,
                ["Bps"] = 809,
                ["Eps"] = 701,
                ["Tsr"] = 179,
                ["Sbr"] = 11,
                ["Hbr"] = 11,
            });
        }

        [TestMethod]
        public void SemiAteTest_RecordTypeCounts_AreExpected()
        {
            AssertRecordTypeCounts(LoadRecords("semi-ate/test.stdf"), new Dictionary<string, int>
            {
                ["StartOfStreamRecord"] = 1,
                ["EndOfStreamRecord"] = 1,
                ["Far"] = 1,
                ["Wir"] = 1,
            });
        }

        [TestMethod]
        public void Demofile_Mir_HasExpectedFields()
        {
            var mir = LoadRecords("pystdf/demofile.stdf").OfType<Mir>().Single();
            Assert.AreEqual(new DateTime(2001, 6, 5, 9, 18, 6), mir.SetupTime);
            Assert.AreEqual(new DateTime(2001, 6, 6, 1, 13, 45), mir.StartTime);
            Assert.AreEqual((byte)1, mir.StationNumber);
            Assert.AreEqual("E", mir.ModeCode);
            Assert.AreEqual("W118892", mir.LotId);
            Assert.AreEqual("AB24ROOM", mir.PartType);
            Assert.AreEqual("galaxy-t", mir.NodeName);
            Assert.AreEqual("A530", mir.TesterType);
            Assert.AreEqual("ab248ea05", mir.JobName);
            Assert.AreEqual("03", mir.SublotId);
            Assert.AreEqual("ENG", mir.OperatorName);
            Assert.AreEqual("Z23", mir.TestCode);
        }

        [TestMethod]
        public void Lot2_Mir_HasExpectedFields()
        {
            var mir = LoadRecords("pystdf/lot2.stdf").OfType<Mir>().Single();
            Assert.AreEqual("GAL-LOT", mir.LotId);
            Assert.AreEqual("GOLD8BAR", mir.PartType);
            Assert.AreEqual("mobile-05", mir.JobName);
            Assert.AreEqual("02", mir.SublotId);
            Assert.AreEqual("ews", mir.OperatorName);
            Assert.AreEqual("E38", mir.TestCode);
        }

        [TestMethod]
        public void Lot3_Mir_HasExpectedFields()
        {
            var mir = LoadRecords("pystdf/lot3.stdf").OfType<Mir>().Single();
            Assert.AreEqual("GAL-LOT", mir.LotId);
            Assert.AreEqual("GOLD8BAR", mir.PartType);
            Assert.AreEqual("mobile-05", mir.JobName);
            Assert.AreEqual("03", mir.SublotId);
            Assert.AreEqual("ews", mir.OperatorName);
            Assert.AreEqual("E38", mir.TestCode);
        }

        [TestMethod]
        public void SemiAteTest_Far_And_Wir_HaveExpectedFields()
        {
            var records = LoadRecords("semi-ate/test.stdf");

            var far = records.OfType<Far>().Single();
            Assert.AreEqual((byte)2, far.CpuType); //2 = リトルエンディアン
            Assert.AreEqual((byte)4, far.StdfVersion);

            var wir = records.OfType<Wir>().Single();
            Assert.AreEqual((byte)1, wir.HeadNumber);
            Assert.AreEqual((byte)1, wir.SiteGroup);
            Assert.AreEqual(new DateTime(2022, 6, 20, 19, 57, 26), wir.StartTime);
            Assert.AreEqual("WFR_ID_123456789", wir.WaferId);
        }
    }
}
