using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ChangeSky = 1060, HideRoomUI = 1064, ShowRoomUI = 1065;
        private bool roomPhoto = false;
        private string[] skyNames = new string[] { "夜空", "深緑", "溶岩", "星空" };
        private int[] skyBottom = new int[] { 0x092236, 0x210e29, 0x151036 };

        private bool VistaInput(int action)
        {
            if (!roomView) return false;
            if (action == ShowRoomUI) { roomPhoto = false; return true; }
            if (roomPhoto) return true;
            if (action == HideRoomUI) { roomPhoto = true; toast = 0; return true; }
            if (action < ChangeSky || action >= ChangeSky+4) return false;
            int sky = action - ChangeSky;
            if (sky > 0 && (save.relicFull & (1 << (sky-1))) == 0)
            {
                Tell(ruinNames[sky-1] + "を完全制覇しよう");
                return true;
            }
            toast = 0;
            save.lodgeSky = sky;
            changed = true;
            return true;
        }

        private void VistaBackdrop(int sky)
        {
            int tint = ruinColors[sky];
            Rect(0, -menuPad, 432, 820 + menuPad * 2, skyBottom[sky]);
            float height = 476 + menuPad;
            Tile(803 + sky, 216, height*0.5f - menuPad, 432, height);
            Tile(35, 216, 454, 611, 261, tint, 0.24f);
            float t = save.simpleArt ? 0 : time;
            for (int j = 0; j < 35; j++)
            {
                float p = (j*0.3753f + t*(sky == 1 ? 0.13f : 0.042f)) % 1;
                float x = (j*117+31)%432 + Mathf.Sin(t+j)*7;
                float y = -menuPad + (sky == 1 ? 1-p : p) * (630 + menuPad);
                float a = Mathf.Sin(p*3.14159f);
                if (sky == 0) Tile(32, x, y, 8, 5, j%3==0 ? Gold : 0xaaff89, a, j+t);
                else if (sky == 1) Tile(35,x,y,12,26,j%2==0 ? Gold : 0xff463b,a*0.84f);
                else Tile(37,x,y,8+j%9,8+j%9,j%3==0 ? 0xffddaa : 0xc5f7ff,a);
            }
            if (sky == 2 && !save.simpleArt)
            {
                float age = (t * 0.21f) % 1;
                if (age < 0.3f)
                {
                    float x = 392 - 920*age, y = 8 - menuPad + 474*age;
                    Line(x+76,y-39,x,y,3,0xaeaaff,0.7f);
                    Tile(37, x,y,24,24,Paper);
                }
            }
        }

        private void ViewOptions()
        {
            if (roomPhoto)
            {
                DismissOutside(ShowRoomUI, 0, 0, 0, 0);
                Zone(ShowRoomUI, 0, -menuPad, 432, 820+2*menuPad);
                return;
            }
            float y = 620 + menuPad * 0.6f;
            if (OpenRegions() > 0)
            {
                if (toast <= 0) Relief("部屋の背景", 216, y-30, 17, Gold, 315);
                for (int k = 0; k < 4; k++)
                {
                    bool open = k==0 || (save.relicFull & (1 << (k-1))) != 0;
                    bool on = save.lodgeSky == k;
                    float x = 13 + 102*k;
                    Panel(x, y, 98, 63, on ? Gold : Rim, 0x231e46, 7);
                    if (k > 0) Tile(791+k, x+49, y+31, 92, 56, Paper, open ? 1 : 0.44f);
                    else Tile(751, x+49,y+23,35,49);
                    if (!open) Tile(LockArt, x+49, y+18, 32, 32);
                    if (on) Tile(CheckArt, x+16,y+14,25,25);
                    Pop(skyNames[k], x+49,y+46,15,on ? Gold : Paper,85,1.48f);
                    Zone(ChangeSky+k,x,y,98,63);
                }
            }
            y = 721 + menuPad*0.85f;
            Button(HideRoomUI, "表示を隠す", 24, y, 180, 62, 2, 17);
            Button(LodgeUndo, "模様替え", 215, y, 193, 62, 1, 17);
            DismissOutside(LodgeUndo, 0, 0, 0, 0);
        }
    }
}
