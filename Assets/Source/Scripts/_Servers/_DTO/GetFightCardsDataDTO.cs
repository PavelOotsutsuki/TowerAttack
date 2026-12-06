using System;

namespace Servers.DTO
{
    [Serializable]
    public class GetFightCardsDataDTO
    {
        public Guid id_fightcard;
        public int card_number;
        public bool is_cursed_by_fight;
        public int? id_card;
        public int? id_card_player1;
        public int? id_card_player2;
        public Guid player1_id;
        public Guid player2_id;
        public string url0;
        public int? id_sound_classname_type0;
        public int? countSounds0;
        public string description0;
        public string feature0;
        public string name0;
        public int? effect_duration0;
        public int? card_capability0;
        public int? card_person_type0;
        public bool? is_cursed_by_card0;
        public string url1;
        public int? id_sound_classname_type1;
        public int? countSounds1;
        public string description1;
        public string feature1;
        public string name1;
        public int? effect_duration1;
        public int? card_capability1;
        public int? card_person_type1;
        public bool? is_cursed_by_card1;
        public string url2;
        public int? id_sound_classname_type2;
        public int? countSounds2;
        public string description2;
        public string feature2;
        public string name2;
        public int? effect_duration2;
        public int? card_capability2;
        public int? card_person_type2;
        public bool? is_cursed_by_card2;
    }
}