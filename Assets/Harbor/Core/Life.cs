using System;

namespace Harbor
{
    public enum Place { Home, Market, Lake, Miwa }
    public enum Routine { MorningWalk, FruitStand, Lakeside }

    [Serializable]
    public sealed class District
    {
        public string id, title;
        public int monthlyRent, fruitPrice;
        public float homeX, marketX, parkX;

        public bool Valid => !string.IsNullOrWhiteSpace(id) && monthlyRent > 0 &&
            fruitPrice > 0 && Math.Abs(homeX) <= 16 && Math.Abs(marketX) <= 16 &&
            Math.Abs(parkX) <= 16 && Math.Abs(homeX - marketX) > 6;
    }

    [Serializable]
    public sealed class Resident
    {
        public int version;
        public string districtId, nickname;
        public int age, yen, day, minute, fruit, friendship, lastTalk, paidUntil;
        public bool visited;
        public float x, z;

        public bool Valid(District district)
        {
            return version == 1 && districtId == district.id &&
                !string.IsNullOrWhiteSpace(nickname) && nickname.Length <= 16 &&
                age >= 18 && age <= 90 && yen >= 0 && day >= 1 && day < 1000000 &&
                minute >= 0 && minute < 1440 && fruit >= 0 && fruit <= 99 &&
                friendship >= 0 && friendship <= day && lastTalk >= 0 && lastTalk <= day &&
                paidUntil >= 0 && paidUntil <= day + 29 &&
                Math.Abs(x) <= 19 && z >= -10 && z <= 9;
        }
    }

    // Domain time is independent of frame rate. Rent is a voluntary 30-day lease.
    public sealed class Life
    {
        public readonly District Area;
        public readonly Resident State;
        public bool HasHome => State.paidUntil >= State.day;
        public Routine Schedule => State.minute < 600 ? Routine.MorningWalk :
            State.minute < 960 ? Routine.FruitStand : Routine.Lakeside;
        public string Goal => !HasHome ? "看看湖边公寓" :
            State.fruit == 0 && State.friendship == 0 ? "到果蔬店买一袋蜜柑" :
            !State.visited ? "去湖畔散步" :
            State.lastTalk != State.day ? "找美和聊聊" : "自由探索，或回家休息";
        public Life(District area, Resident resident)
        {
            if (area == null || !area.Valid || resident == null || !resident.Valid(area))
                throw new ArgumentException("存档或街区配置无效");
            Area = area;
            State = resident;
        }

        public static Life Begin(District area, string name, int age, int yen)
        {
            return new Life(area, new Resident {
                version = 1, districtId = area.id, nickname = name?.Trim(),
                age = age, yen = yen, day = 1, minute = 480, x = area.homeX, z = -3
            });
        }

        public void Advance(int minutes)
        {
            if (minutes < 0 || minutes > 1440) throw new ArgumentOutOfRangeException();
            State.minute += minutes;
            State.day += State.minute / 1440;
            State.minute %= 1440;
        }

        public string Prompt(Place place)
        {
            switch (place)
            {
                case Place.Home: return HasHome ? "休息到次日 08:00" : $"租住 30 天  ¥{Area.monthlyRent:N0}";
                case Place.Market: return $"买一袋蜜柑  ¥{Area.fruitPrice:N0}";
                case Place.Lake: return "在湖边坐一会儿  +30 分钟";
                case Place.Miwa: return State.fruit > 0 && State.lastTalk != State.day ?
                    "分享一袋蜜柑，和美和聊天" : "和美和聊天";
                default: throw new ArgumentOutOfRangeException();
            }
        }

        public string Interact(Place place)
        {
            switch (place)
            {
                case Place.Home:
                    if (HasHome)
                    {
                        State.day++;
                        State.minute = 480;
                        return HasHome ? "早安，今天想去哪里？" : "租期已满，可以重新租住。";
                    }
                    if (State.yen < Area.monthlyRent) return "余额不足，仍可自由探索。";
                    State.yen -= Area.monthlyRent;
                    State.paidUntil = State.day + 29;
                    return "入住成功！租金已付到第 " + State.paidUntil + " 天。";
                case Place.Market:
                    if (State.fruit >= 99) return "背包已满。";
                    if (State.yen < Area.fruitPrice) return "余额不足。";
                    State.yen -= Area.fruitPrice;
                    State.fruit++;
                    return "买到了新鲜蜜柑。";
                case Place.Lake:
                    State.visited = true;
                    Advance(30);
                    return "湖面起风了，半小时过去了。";
                case Place.Miwa:
                    if (State.lastTalk == State.day) return "美和说，明天见！";
                    State.lastTalk = State.day;
                    State.friendship++;
                    if (State.fruit == 0) return "美和说，一起散步吧。  好感 +1";
                    State.fruit--;
                    return "美和收下蜜柑。下次换我带茶！  好感 +1";
                default: throw new ArgumentOutOfRangeException();
            }
        }
    }
}
