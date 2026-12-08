using System.Collections.Generic;
using Cards.Effects;
using UnityEngine;
using Tools;

namespace Cards
{
    public class CardCreator : TowerAttackMonoBehaviour
    {
        [SerializeField] private Card _simpleTemplate;
        [SerializeField] private Card _template_1_Zhyzha;
        [SerializeField] private Card _template_2_Greedy;
        [SerializeField] private Card _template_3_Pyromancer;
        [SerializeField] private Card _template_4_CoolBookie;
        [SerializeField] private Card _template_5_BlindOldMan;
        [SerializeField] private Card _template_6_DetectiveRhodes;
        [SerializeField] private Card _template_7_BlueGnome;
        [SerializeField] private Card _template_8_TimeLord;
        [SerializeField] private Card _template_9_ThreeGuys;
        [SerializeField] private Card _template_10_TimeMistress;
        [SerializeField] private Card _template_11_SharpSnake;
        [SerializeField] private Card _template_12_ImpArmy;
        [SerializeField] private Card _template_13_CursedMark;
        [SerializeField] private Card _template_14_RushingMailman;
        [SerializeField] private Card _template_15_Schemer;
        [SerializeField] private Card _template_16_Mime;
        [SerializeField] private Card _template_17_RedGnome;
        [SerializeField] private Card _template_18_TimeChild;
        [SerializeField] private Card _template_19_Undergrounder;
        [SerializeField] private Card _template_20_RobinGood;
        [SerializeField] private Card _template_21_General;
        [SerializeField] private Card _template_22_FateMistress;
        [SerializeField] private Card _template_23_FoolishMonk;
        [SerializeField] private Card _template_24_LeftEyedSister;
        [SerializeField] private Card _template_25_JusticeBull;
        [SerializeField] private Card _template_26_PatriarchCorall;
        [SerializeField] private Card _template_27_GreenGnome;
        [SerializeField] private Card _template_28_LittleBrother;
        [SerializeField] private Card _template_29_BrothersMother;
        [SerializeField] private Card _template_30_Scarecrow;
        [SerializeField] private Card _template_31_LuckyHorseshoe;
        [SerializeField] private Card _template_32_WiseMonk;
        [SerializeField] private Card _template_33_CowsHerd;
        [SerializeField] private Card _template_34_HungryOgre;
        [SerializeField] private Card _template_35_Sharper;
        [SerializeField] private Card _template_36_Gunner;
        [SerializeField] private Card _template_37_WhiteGnome;
        [SerializeField] private Card _template_38_MiddleBrother;
        [SerializeField] private Card _template_39_DeadOgre;
        [SerializeField] private Card _template_40_OutOfControlBus;
        [SerializeField] private Card _template_41_CursedMailman;
        [SerializeField] private Card _template_42_RightEyedSister;
        [SerializeField] private Card _template_43_StrongOgre;
        [SerializeField] private Card _template_44_MafiaBoss;
        [SerializeField] private Card _template_45_PyromancersManuscript;
        [SerializeField] private Card _template_46_FalsePrince;
        [SerializeField] private Card _template_47_BlackGnome;
        [SerializeField] private Card _template_48_BigBrother;
        [SerializeField] private Card _template_49_LastChance;
        [SerializeField] private Card _template_50_FallenGuardian;

        private Dictionary<EffectType, Card> _createPairs; // readonly
        private Dictionary<EffectType, string> _audioUrls; // readonly

        public void Init()
        {
            StartInit();

            _createPairs = new Dictionary<EffectType, Card>();
            _audioUrls = new Dictionary<EffectType, string>();

            _createPairs.Add(EffectType.Zhyzha, _template_1_Zhyzha);
            _createPairs.Add(EffectType.Greedy, _template_2_Greedy);
            _createPairs.Add(EffectType.Pyromancer, _template_3_Pyromancer);
            _createPairs.Add(EffectType.CoolBookie, _template_4_CoolBookie);
            _createPairs.Add(EffectType.BlindOldMan, _template_5_BlindOldMan);
            _createPairs.Add(EffectType.DetectiveRhodes, _template_6_DetectiveRhodes);
            _createPairs.Add(EffectType.BlueGnome, _template_7_BlueGnome);
            _createPairs.Add(EffectType.TimeLord, _template_8_TimeLord);
            _createPairs.Add(EffectType.ThreeGuys, _template_9_ThreeGuys);
            _createPairs.Add(EffectType.TimeMistress, _template_10_TimeMistress);
            _createPairs.Add(EffectType.SharpSnake, _template_11_SharpSnake);
            _createPairs.Add(EffectType.ImpArmy, _template_12_ImpArmy);
            _createPairs.Add(EffectType.CursedMark, _template_13_CursedMark);
            _createPairs.Add(EffectType.RushingMailman, _template_14_RushingMailman);
            _createPairs.Add(EffectType.Schemer, _template_15_Schemer);
            _createPairs.Add(EffectType.Mime, _template_16_Mime);
            _createPairs.Add(EffectType.RedGnome, _template_17_RedGnome);
            _createPairs.Add(EffectType.TimeChild, _template_18_TimeChild);
            _createPairs.Add(EffectType.Undergrounder, _template_19_Undergrounder);
            _createPairs.Add(EffectType.RobinGood, _template_20_RobinGood);
            _createPairs.Add(EffectType.General, _template_21_General);
            _createPairs.Add(EffectType.FateMistress, _template_22_FateMistress);
            _createPairs.Add(EffectType.FoolishMonk, _template_23_FoolishMonk);
            _createPairs.Add(EffectType.LeftEyedSister, _template_24_LeftEyedSister);
            _createPairs.Add(EffectType.JusticeBull, _template_25_JusticeBull);
            _createPairs.Add(EffectType.PatriarchCorall, _template_26_PatriarchCorall);
            _createPairs.Add(EffectType.GreenGnome, _template_27_GreenGnome);
            _createPairs.Add(EffectType.LittleBrother, _template_28_LittleBrother);
            _createPairs.Add(EffectType.BrothersMother, _template_29_BrothersMother);
            _createPairs.Add(EffectType.Scarecrow, _template_30_Scarecrow);
            _createPairs.Add(EffectType.LuckyHorseshoe, _template_31_LuckyHorseshoe);
            _createPairs.Add(EffectType.WiseMonk, _template_32_WiseMonk);
            _createPairs.Add(EffectType.CowsHerd, _template_33_CowsHerd);
            _createPairs.Add(EffectType.HungryOgre, _template_34_HungryOgre);
            _createPairs.Add(EffectType.Sharper, _template_35_Sharper);
            _createPairs.Add(EffectType.Gunner, _template_36_Gunner);
            _createPairs.Add(EffectType.WhiteGnome, _template_37_WhiteGnome);
            _createPairs.Add(EffectType.MiddleBrother, _template_38_MiddleBrother);
            _createPairs.Add(EffectType.DeadOgre, _template_39_DeadOgre);
            _createPairs.Add(EffectType.OutOfControlBus, _template_40_OutOfControlBus);
            _createPairs.Add(EffectType.CursedMailman, _template_41_CursedMailman);
            _createPairs.Add(EffectType.RightEyedSister, _template_42_RightEyedSister);
            _createPairs.Add(EffectType.StrongOgre, _template_43_StrongOgre);
            _createPairs.Add(EffectType.MafiaBoss, _template_44_MafiaBoss);
            _createPairs.Add(EffectType.PyromancersManuscript, _template_45_PyromancersManuscript);
            _createPairs.Add(EffectType.FalsePrince, _template_46_FalsePrince);
            _createPairs.Add(EffectType.BlackGnome, _template_47_BlackGnome);
            _createPairs.Add(EffectType.BigBrother, _template_48_BigBrother);
            _createPairs.Add(EffectType.LastChance, _template_49_LastChance);
            _createPairs.Add(EffectType.FallenGuardian, _template_50_FallenGuardian);

            //             "1/Zhyzha_1"
            // "2/Greedy_2"
            // "3/Pyromancer_3"
            // "4/CoolBookie_4"
            // "5/BlindOldMan_5"
            // "6/DetectiveRhodes_6"
            // "7/BlueGnome_7"
            // "8/TimeLord_8"
            // "9/ThreeGuys_9"
            // "10/TimeMistress_10"
            // "11/SharpSnake_11"
            // "12/ImpArmy_12"
            // "13/CursedMark_13"
            // "14/RushingMailman_14"
            // "15/Schemer_15"
            // "16/Mime_16"
            // "17/RedGnome_17"
            // "18/TimeChild_18"
            // "19/Undergrounder_19"
            // "20/RobinGood_20"
            // "21/General_21"
            // "22/FateMistress_22"
            // "23/FoolishMonk_23"
            // "24/LeftEyedSister_24"
            // "25/JusticeBull_25"
            // "26/PatriarchCorall_26"
            // "27/GreenGnome_27"
            // "28/LittleBrother_28"
            // "29/BrothersMother_29"
            // "30/Scarecrow_30"
            // "31/LuckyHorseshoe_31"
            // "32/WiseMonk_32"
            // "33/CowsHerd_33"
            // "34/HungryOgre_34"
            // "35/Sharper_35"
            // "36/Gunner_36"
            // "37/WhiteGnome_37"
            // "38/MiddleBrother_38"
            // "39/DeadOgre_39"
            // "40/OutOfControlBus_40"
            // "41/CursedMailman_41"
            // "42/RightEyedSister_42"
            // "43/StrongOgre_43"
            // "44/MafiaBoss_44"
            // "45/PyromancersManuscript_45"
            // "46/FalsePrince_46"
            // "47/BlackGnome_47"
            // "48/BigBrother_48"
            // "49/LastChance_49"
            // "50/FallenGuardian_50"

            _audioUrls.Add(EffectType.Zhyzha, "1/Zhyzha_1");
            _audioUrls.Add(EffectType.Greedy, "2/Greedy_2");
            _audioUrls.Add(EffectType.Pyromancer, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.CoolBookie, "4/CoolBookie_4");
            _audioUrls.Add(EffectType.BlindOldMan, "5/BlindOldMan_5");
            _audioUrls.Add(EffectType.DetectiveRhodes, "6/DetectiveRhodes_6");
            _audioUrls.Add(EffectType.BlueGnome, "7/BlueGnome_7");
            _audioUrls.Add(EffectType.TimeLord, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.ThreeGuys, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.TimeMistress, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.SharpSnake, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.ImpArmy, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.CursedMark, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.RushingMailman, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.Schemer, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.Mime, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.RedGnome, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.TimeChild, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.Undergrounder, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.RobinGood, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.General, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.FateMistress, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.FoolishMonk, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.LeftEyedSister, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.JusticeBull, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.PatriarchCorall, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.GreenGnome, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.LittleBrother, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.BrothersMother, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.Scarecrow, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.LuckyHorseshoe, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.WiseMonk, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.CowsHerd, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.HungryOgre, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.Sharper, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.Gunner, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.WhiteGnome, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.MiddleBrother, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.DeadOgre, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.OutOfControlBus, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.CursedMailman, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.RightEyedSister, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.StrongOgre, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.MafiaBoss, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.PyromancersManuscript, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.FalsePrince, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.BlackGnome, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.BigBrother, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.LastChance, "3/Pyromancer_3");
            _audioUrls.Add(EffectType.FallenGuardian, "3/Pyromancer_3");
        }

        protected override void OnBeforeDestroy()
        {
            _simpleTemplate = null;
            _template_1_Zhyzha = null;
            _template_2_Greedy = null;
            _template_3_Pyromancer = null;
            _template_4_CoolBookie = null;
            _template_5_BlindOldMan = null;
            _template_6_DetectiveRhodes = null;
            _template_7_BlueGnome = null;
            _template_8_TimeLord = null;
            _template_9_ThreeGuys = null;
            _template_10_TimeMistress = null;
            _template_11_SharpSnake = null;
            _template_12_ImpArmy = null;
            _template_13_CursedMark = null;
            _template_14_RushingMailman = null;
            _template_15_Schemer = null;
            _template_16_Mime = null;
            _template_17_RedGnome = null;
            _template_18_TimeChild = null;
            _template_19_Undergrounder = null;
            _template_20_RobinGood = null;
            _template_21_General = null;
            _template_22_FateMistress = null;
            _template_23_FoolishMonk = null;
            _template_24_LeftEyedSister = null;
            _template_25_JusticeBull = null;
            _template_26_PatriarchCorall = null;
            _template_27_GreenGnome = null;
            _template_28_LittleBrother = null;
            _template_29_BrothersMother = null;
            _template_30_Scarecrow = null;
            _template_31_LuckyHorseshoe = null;
            _template_32_WiseMonk = null;
            _template_33_CowsHerd = null;
            _template_34_HungryOgre = null;
            _template_35_Sharper = null;
            _template_36_Gunner = null;
            _template_37_WhiteGnome = null;
            _template_38_MiddleBrother = null;
            _template_39_DeadOgre = null;
            _template_40_OutOfControlBus = null;
            _template_41_CursedMailman = null;
            _template_42_RightEyedSister = null;
            _template_43_StrongOgre = null;
            _template_44_MafiaBoss = null;
            _template_45_PyromancersManuscript = null;
            _template_46_FalsePrince = null;
            _template_47_BlackGnome = null;
            _template_48_BigBrother = null;
            _template_49_LastChance = null;
            _template_50_FallenGuardian = null;
            _createPairs = null;
            _audioUrls = null;

            base.OnBeforeDestroy();
        }

        public Card CreateInstantly(EffectType cardName, Transform parent)
        {
            CheckThis();

            Card template = _createPairs[cardName];

            Card createdCard = Instantiate(template, parent);

            return createdCard;
        }

        public Card CreateInstantly(Transform parent)
        {
            CheckThis();

            Card template = _simpleTemplate;

            Card createdCard = Instantiate(template, parent);

            return createdCard;
        }

        public string GetAudioUrl(EffectType cardName)
        {
            CheckThis();

            return _audioUrls[cardName];
        }

        public Card CreateInstantly(EffectType cardName)
        {
            CheckThis();

            Card template = _createPairs[cardName];

            Card createdCard = Instantiate(template);

            return createdCard;
        }

        public Card CreateInstantly()
        {
            CheckThis();

            Card template = _simpleTemplate;

            Card createdCard = Instantiate(template);

            return createdCard;
        }
    }
}