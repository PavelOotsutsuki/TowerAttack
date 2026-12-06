using System;
using System.Collections.Generic;
using Cards.Effects;
using Cards.Views;
using UnityEngine;
using Tools;

namespace GameFields.Effects
{
    public class VariantCardCreator : TowerAttackMonoBehaviour
    {
        [Header("22: FateMistress")]

        [SerializeField] private VariantCard _fateMistress_FatefulAttack_template;
        [SerializeField] private VariantCard _fateMistress_FatesInevitability_template;

        [Space]
        [Header("----------------------------")]
        [Space]

        [Header("25: JusticeBull")]

        [SerializeField] private VariantCard _justiceBull_SmallerOnesArmy_template;
        [SerializeField] private VariantCard _justiceBull_BigOnesArmy_template;

        [Space]
        [Header("----------------------------")]
        [Space]

        [Header("34: HungryOgre")]

        [SerializeField] private VariantCard _hungryOgre_SilentSearch_template;
        [SerializeField] private VariantCard _hungryOgre_HighProfileCrime_template;

        [Space]
        [Header("----------------------------")]
        [Space]

        [Header("43: StrongOgre")]

        [SerializeField] private VariantCard _strongOgre_WeakBlow_template;
        [SerializeField] private VariantCard _strongOgre_StrongBlow_template;

        [Space]
        [Header("----------------------------")]
        [Space]

        [Header("50: FallenGuardian")]

        [SerializeField] private VariantCard _fallenGuardian_NightSight_template;
        [SerializeField] private VariantCard _fallenGuardian_HeightenedSenses_template;

        private readonly Dictionary<EffectType, VariantCard[]> _effectsVariantsTemplates = new Dictionary<EffectType, VariantCard[]>(); 

        public void Init()
        {
            _effectsVariantsTemplates.Add(EffectType.FateMistress,
                new VariantCard[2]
                {
                    _fateMistress_FatefulAttack_template,
                    _fateMistress_FatesInevitability_template
                });

            _effectsVariantsTemplates.Add(EffectType.JusticeBull,
                new VariantCard[2]
                {
                    _justiceBull_SmallerOnesArmy_template,
                    _justiceBull_BigOnesArmy_template
                });

            _effectsVariantsTemplates.Add(EffectType.HungryOgre,
                new VariantCard[2]
                {
                    _hungryOgre_SilentSearch_template,
                    _hungryOgre_HighProfileCrime_template
                });

            _effectsVariantsTemplates.Add(EffectType.StrongOgre,
                new VariantCard[2]
                {
                    _strongOgre_WeakBlow_template,
                    _strongOgre_StrongBlow_template
                });

            _effectsVariantsTemplates.Add(EffectType.FallenGuardian,
                new VariantCard[2]
                {
                    _fallenGuardian_NightSight_template,
                    _fallenGuardian_HeightenedSenses_template
                });
        }

        public IReadOnlyList<VariantCard> CreateByEffect(EffectType type)
        {
            if (_effectsVariantsTemplates.ContainsKey(type) == false)
                throw new NullReferenceException("Variants is not founded");

            return CreateVariantsByTemplates(_effectsVariantsTemplates[type]);
        }

        private IReadOnlyList<VariantCard> CreateVariantsByTemplates(VariantCard[] templates)
        {
            List<VariantCard> variantCards = new List<VariantCard>();

            foreach (VariantCard template in templates)
            {
                VariantCard variantCard = Instantiate(template);
                variantCard.Init();
                variantCards.Add(variantCard);
            }

            return variantCards;
        }
    }
}