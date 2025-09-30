using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RfqEbr.Models.RatioFabric
{
    //public static class RatioPlanner
    //{
    //    public static List<RatioPlanRow> BuildPlan(List<SizeQty> sizes, int maxCom = 4)
    //    {
    //        var result = new List<RatioPlanRow>();
    //        var work = sizes.ToDictionary(s => s.Size, s => s.Qty);

    //        while (work.Values.Any(v => v > 0))
    //        {
    //            var row = new RatioPlanRow();
    //            row.Ratios = sizes.ToDictionary(s => s.Size, s => 0);
    //            row.Values = sizes.ToDictionary(s => s.Size, s => 0);

    //            int com = 0;
    //            int layer = work.Values.Where(v => v > 0).DefaultIfEmpty(0).Min();

    //            foreach (var s in sizes.OrderBy(x => x.Size)) // order ตาม Size
    //            {
    //                if (work[s.Size] == 0) continue;

    //                if (s.Size == "L" && com + 2 <= maxCom)
    //                {
    //                    row.Ratios[s.Size] = 2;
    //                    row.Values[s.Size] = 2 * layer;
    //                    work[s.Size] -= layer;
    //                    com += 2;
    //                }
    //                else if (com + 1 <= maxCom)
    //                {
    //                    row.Ratios[s.Size] = 1;
    //                    row.Values[s.Size] = 1 * layer;
    //                    work[s.Size] -= layer;
    //                    com += 1;
    //                }
    //            }

    //            row.Layer = layer;
    //            row.COM = com;
    //            row.Total = row.Values.Values.Sum();

    //            result.Add(row);
    //        }

    //        return result;
    //    }
    //}



    public static class RatioPlanner
    {
        public static List<RatioPlanRow> BuildPlan(
          List<SizeQty> sizes,
          int maxCom = 4,
          int overshootAllowance = 3,
          string targetSize = "L"
      )
        {
            var result = new List<RatioPlanRow>();
            var work = sizes.ToDictionary(s => s.Size, s => s.Qty);
            var ordered = sizes.OrderBy(s => s.Size).ToList();

            while (work.Values.Any(v => v > 0))
            {
                // 🔷 ทางลัด: เหลือเฉพาะ targetSize ตัวเดียว
                var active = work.Where(kv => kv.Value > 0).Select(kv => kv.Key).ToList();
                if (active.Count == 1 && active[0] == targetSize)
                {
                    int remain = work[targetSize];

                    if (remain >= maxCom)
                    {
                        // 1) แถว COM=4 เต็ม ๆ
                        int fullLayers = remain / maxCom;   // floor
                        if (fullLayers > 0)
                        {
                            var rowFull = new RatioPlanRow
                            {
                                Ratios = ordered.ToDictionary(s => s.Size, _ => 0),
                                Values = ordered.ToDictionary(s => s.Size, _ => 0),
                                Layer = fullLayers,
                                COM = maxCom
                            };
                            rowFull.Ratios[targetSize] = maxCom;
                            rowFull.Values[targetSize] = fullLayers * maxCom;
                            rowFull.Total = rowFull.Values.Values.Sum();

                            work[targetSize] -= rowFull.Values[targetSize];
                            result.Add(rowFull);
                        }

                        // 2) ถ้ามีเศษ <4 → แถว COM=1
                        int remainAfter = work[targetSize];
                        if (remainAfter > 0)
                        {
                            var rowRemainder = new RatioPlanRow
                            {
                                Ratios = ordered.ToDictionary(s => s.Size, _ => 0),
                                Values = ordered.ToDictionary(s => s.Size, _ => 0),
                                Layer = remainAfter,
                                COM = 1
                            };
                            rowRemainder.Ratios[targetSize] = 1;
                            rowRemainder.Values[targetSize] = remainAfter;
                            rowRemainder.Total = remainAfter;

                            work[targetSize] = 0;
                            result.Add(rowRemainder);
                        }
                        continue;
                    }
                    else
                    {
                        // เคสเหลือน้อยกว่า 4 → แถวเดียว COM=1
                        var rowOnly = new RatioPlanRow
                        {
                            Ratios = ordered.ToDictionary(s => s.Size, _ => 0),
                            Values = ordered.ToDictionary(s => s.Size, _ => 0),
                            Layer = remain,
                            COM = 1
                        };
                        rowOnly.Ratios[targetSize] = 1;
                        rowOnly.Values[targetSize] = remain;
                        rowOnly.Total = remain;

                        work[targetSize] = 0;
                        result.Add(rowOnly);
                        continue;
                    }
                }
                // ----- Step 1: initial candidate -----
                var cand = ordered.ToDictionary(s => s.Size, s => 0);
                foreach (var s in ordered)
                {
                    if (work[s.Size] <= 0) continue;
                    cand[s.Size] = s.Size == targetSize ? 2 : 1;
                }
                int com = cand.Values.Sum();

                // ----- Step 2: reduce if > maxCom (drop target first) -----
                if (com > maxCom)
                {
                    if (cand.ContainsKey(targetSize) && cand[targetSize] > 0)
                        cand[targetSize] = 0;

                    com = cand.Values.Sum();

                    if (com > maxCom)
                    {
                        foreach (var k in cand.Keys.ToList()) cand[k] = 0;

                        var nonTarget = ordered.Where(s => s.Size != targetSize && work[s.Size] > 0).ToList();
                        if (nonTarget.Any())
                        {
                            var minKey = nonTarget.OrderBy(s => work[s.Size]).First().Size;
                            cand[minKey] = 1;
                        }

                        var rest = nonTarget
                            .Where(s => cand[s.Size] == 0)
                            .OrderByDescending(s => work[s.Size])
                            .Take(maxCom - 1);

                        foreach (var s in rest) cand[s.Size] = 1;
                        com = cand.Values.Sum();
                    }
                }

                // ----- Step 3: fill if < maxCom (ใส่ L=1 ก่อน, แล้วค่อยอัปเกรด) -----
                if (com < maxCom)
                {
                    if (cand.ContainsKey(targetSize) && cand[targetSize] == 0 && work[targetSize] > 0)
                    {
                        cand[targetSize] = 1;
                        com = cand.Values.Sum();
                    }

                    if (com < maxCom && cand.ContainsKey(targetSize) && cand[targetSize] == 1 && work[targetSize] > 0)
                    {
                        if (com + 1 <= maxCom)
                        {
                            cand[targetSize] = 2;
                            com = cand.Values.Sum();
                        }
                    }

                    if (com < maxCom)
                    {
                        var upgradable = ordered
                            .Where(s => cand[s.Size] == 1 && work[s.Size] > 0 && s.Size != targetSize)
                            .OrderByDescending(s => work[s.Size]);

                        foreach (var s in upgradable)
                        {
                            if (com + 1 > maxCom) break;
                            cand[s.Size] = 2;
                            com = cand.Values.Sum();
                            if (com >= maxCom) break;
                        }
                    }

                    if (com < maxCom && cand.Keys.Count(k => cand[k] > 0) == 1 && cand.ContainsKey(targetSize))
                    {
                        cand[targetSize] = maxCom;
                        com = cand.Values.Sum();
                    }
                }

                // ----- Step 4: compute layer -----
                int layerCalc = 0;
                var selected = cand.Where(kv => kv.Value > 0).Select(kv => kv.Key).ToList();

                if (selected.Count == 2 && cand[selected[0]] == 2 && cand[selected[1]] == 2)
                {
                    // ใช้ ceil ปัดขึ้น
                    layerCalc = selected.Min(sz => (int)Math.Ceiling(work[sz] / 2.0));
                    layerCalc = Math.Max(1, layerCalc);
                }
                else
                {
                    int minFeasible = int.MaxValue;
                    foreach (var sz in selected)
                    {
                        int r = cand[sz];
                        int w = work[sz];
                        int feasible = (r == 0) ? int.MaxValue : (w / r);
                        if (feasible < minFeasible) minFeasible = feasible;
                    }
                    layerCalc = Math.Max(1, minFeasible);
                }

                // ----- Step 5: write row & deduct -----
                var row = new RatioPlanRow
                {
                    Ratios = ordered.ToDictionary(s => s.Size, _ => 0),
                    Values = ordered.ToDictionary(s => s.Size, _ => 0),
                    Layer = layerCalc,
                    COM = cand.Values.Sum()
                };

                foreach (var s in ordered)
                {
                    int r = cand[s.Size];
                    int used = r * layerCalc;
                    row.Ratios[s.Size] = r;
                    row.Values[s.Size] = used;
                    work[s.Size] = Math.Max(0, work[s.Size] - used);
                }

                row.Total = row.Values.Values.Sum();
                result.Add(row);
            }

            return result;
        }
    }




}
