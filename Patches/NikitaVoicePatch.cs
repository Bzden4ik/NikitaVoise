using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;

namespace SPTClientModExamples.Patches
{
    // Патч добавляет голоса Никиты Буянова в список доступных кастомизаций,
    // чтобы они отображались в настройках персонажа без команды /nikitasvoice.
    internal class NikitaVoicePatch : ModulePatch
    {
        // ID голосов из WTT-ContentBackport/db/CustomVoices/voices_configs.json
        private const string NIKITA_BEAR_ID = "690d4eef8cef6e31cb0d7b88";
        private const string NIKITA_USEC_ID = "690d4eda458927196f0775f8";

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(CustomizationSolverClass), nameof(CustomizationSolverClass.SetAvailableCustomizations));
        }

        [PatchPostfix]
        static void Postfix(CustomizationSolverClass __instance)
        {
            // Проверяем, что шаблоны голосов Никиты зарегистрированы в словаре
            // (зависимость от WTT-ContentBackport, который их загружает)
            var bearId = new MongoID(NIKITA_BEAR_ID);
            var usecId = new MongoID(NIKITA_USEC_ID);

            bool bearExists = __instance.Dictionary_3.ContainsKey(bearId);
            bool usecExists = __instance.Dictionary_3.ContainsKey(usecId);

            if (!bearExists)
            {
                Plugin.LogSource.LogWarning($"[NikitaVoice] Шаблон NikitaBear ({NIKITA_BEAR_ID}) не найден в Dictionary_3. Убедитесь, что WTT-ContentBackport установлен.");
            }

            if (!usecExists)
            {
                Plugin.LogSource.LogWarning($"[NikitaVoice] Шаблон NikitaUsec ({NIKITA_USEC_ID}) не найден в Dictionary_3. Убедитесь, что WTT-ContentBackport установлен.");
            }

            // Добавляем оба голоса в набор доступных кастомизаций.
            // GetAvailableVoices потом отфильтрует их по фракции игрока.
            __instance.HashSet_0.Add(new GClass1852(bearId, ECustomizationType.Voice, ECustomizationSource.Default));
            __instance.HashSet_0.Add(new GClass1852(usecId, ECustomizationType.Voice, ECustomizationSource.Default));

            Plugin.LogSource.LogInfo("[NikitaVoice] Голоса Никиты добавлены в список доступных кастомизаций.");
        }
    }
}
