using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int DepthMap = 30;
        private const int ShowDepths = 1020, MapFirst = 1021, MapPrev = 1022, MapNext = 1023,
            MapLast = 1024, MapConfirm = 1025, MapFloor = 1030;
        private int mapStart = 1, mapDepth = 1, mapLocked = 0;
        private int[] mapTints = new int[] { 0x7ad6ff, 0x87ffbd, 0xd3a2ff, 0xffaf6c, 0xff899d, 0xe6b4ff };

        private void MapKey(float x, float y)
        {
            float cy = y + PressDepth(ShowDepths) * 3;
            Rounded(x - 17, cy - 17, 34, 34, 7, 0x15102f);
            Tile(801, x, cy, 40, 40);
            Zone(ShowDepths, 80, y-16, 280, 41);
        }

        private bool DepthInput(int action)
        {
            if (page == Home && action == ShowDepths)
            {
                mapDepth = floor;
                mapStart = mapDepth - (mapDepth - 1) % 15;
                mapLocked = 0;
                toast = 0;
                page = DepthMap;
                return true;
            }
            if (page != DepthMap) return false;
            mapLocked = 0;
            if (action == GoHome) { page = Home; return true; }
            if (action == MapConfirm)
            {
                if (mapDepth > 0 && mapDepth <= save.depth)
                {
                    SelectDepth(mapDepth);
                    page = Home;
                }
                return true;
            }
            int last = save.depth - (save.depth - 1) % 15;
            if (action >= MapFirst && action <= MapLast)
            {
                int anchor = action == MapFirst ? 1 : action == MapLast ? last : mapStart + (action == MapNext ? 15 : -15);
                mapStart = Mathf.Clamp(anchor, 1, last);
                mapDepth = action == MapLast ? save.depth : mapStart;
                return true;
            }
            if (action >= MapFloor && action < MapFloor + 15)
            {
                int targetDepth = mapStart + action - MapFloor;
                if (targetDepth > save.depth) mapLocked = targetDepth;
                else mapDepth = targetDepth;
            }
            return true;
        }

        private void DrawDepths()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.89f);
            DismissOutside(GoHome, 13, 24, 406, 771);
            Panel(13, 24, 406, 771, 0x9784dd, 0x231c44, 10);
            Tile(801, 58, 64, 58, 58);
            Relief("階層地図", 216, 64, 25, Gold, 225);
            NavKey(true, 381, 64);
            bool earlier = mapStart > 1, later = mapStart + 15 <= save.depth;
            Button(MapFirst, "最初の階", 27, 105, 96, 52, 1, 15);
            Button(MapLast, "最深到達階", 300, 105, 105, 52, 1, 15);
            for (int s = -1; s <= 1; s += 2)
            {
                bool on = s < 0 ? earlier : later;
                float x = s < 0 ? 150 : 274;
                Panel(x-22, 106, 44, 48, on ? 0x9887ef : Rim, on ? 0x39306c : 0x191637, 6);
                Tile(Chevron, x, 130, 22*s, 24, on ? Gold : Rim);
                if (on) Zone(s < 0 ? MapPrev : MapNext, x-22, 103, 44, 55);
            }
            Label("" + mapStart + " - " + (mapStart + 14), 212, 130, 14, Paper, 0, 77);
            for (int row = 0; row < 3; row++)
            {
                int first = mapStart + 5 * row;
                int area = Mathf.FloorToInt((first - 1) / 5f);
                int theme = mapTints[area % 6];
                float y = 174 + 138*row;
                Panel(26, y, 380, 130, 0x635596, 0x131631, 8);
                Rect(29, y+5, 374, 38, theme, 0.14f);
                Tile(700+area%5, 52, y+24, 36, 36);
                Label(zones[area%6], 75, y+24, 16, theme, -1, 147);
                if (area < 3)
                {
                    Tile(first+4 < save.depth ? CheckArt : LockArt, 251, y+24, 27, 27);
                    Label(ruinNames[area], 330, y+24, 14, first+4 < save.depth ? Aqua : Mist, 0, 125);
                }
                else Label("最高記録 " + Mathf.Clamp(save.depth-first, 0, 5) + " / 5", 386, y+24, 14, Mist, 1, 142);
                for (int j = 0; j < 5; j++)
                {
                    int depth = first+j;
                    bool on = mapDepth == depth, open = depth <= save.depth;
                    float x = 36 + j*73;
                    int action = MapFloor+row*5+j;
                    float top = y+51+3*PressDepth(action);
                    Panel(x, top, 67, 68, on ? Gold : open ? 0x7d8af0 : 0x423960, on ? 0x794a2a : open ? 0x27326a : 0x181534, 7);
                    Tile(!open ? LockArt : j == 4 ? bossIcons[area%12] : depth == save.depth ? 210 : CheckArt,
                        x+34, top+20, 33, 33, Paper, open ? 1 : 0.68f);
                    Pop(""+depth, x+34, top+49, 16, on ? Gold : open ? White : Mist, 59, 1.18f);
                    Zone(action, x, y+48, 67, 75);
                }
            }
            int reviewDepth = mapLocked > 0 ? mapLocked : mapDepth;
            Panel(27, 596, 378, 96, 0x65548e, 0x16112b, 7);
            if (mapLocked > 0)
                Relief("地下" + (mapLocked-1) + "階を突破しよう", 216, 622, 16, 0xffb793, 352);
            else
                Relief((reviewDepth > 30 ? "無限 " : "地下 ") + reviewDepth + " 階    ・    " + "推奨戦力 " + Suggested(reviewDepth,false), 216, 622, 16, Gold, 352);
            int zone = Mathf.FloorToInt((reviewDepth-1)/5f);
            string note = reviewDepth >= 6 ? "遺晶の鉱脈" : "地下探索";
            if (zone < 3 && save.depth <= 5*(zone+1))
                note = ruinNames[zone] + "  ・  地下" + (5*(zone+1)) + "階クリアで解放";
            else if (zone < 3 && reviewDepth % 5 == 0)
                note = ruinNames[zone] + "  ・  " + ((save.relicFull & (1 << zone)) != 0 ? "完全制覇" : HasPrize(zone) ? "クリア" : "未踏");
            Label(note, 216, 662, 15, Lavender, 0, 344);
            Button(GoHome, "戻る", 27, 711, 120, 60, 2, 17);
            Button(mapLocked > 0 ? MapLast : MapConfirm, mapLocked > 0 ? "最深到達階" : (mapDepth > 30 ? "無限 " : "地下") + mapDepth + "階を選ぶ", 156, 711, 249, 60, 0, 18);
        }
    }
}
