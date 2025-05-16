import { definePluginSettings } from "@api/Settings";
import { Devs } from "@utils/constants";
import definePlugin, { OptionType } from "@utils/types";

const settings = definePluginSettings({
    downmix: {
        type: OptionType.BOOLEAN,
        description: "Default",
        default: false
    }
});

export let valueDownmix = "0";

function downmix() {
    switch (valueDownmix) {
        case "0":
            valueDownmix = "1";
            break;
        case "1":
            valueDownmix = "0";
            break;
    }

    update();
}

function update() {
    const { microphonePatcher } = Plugin;

    if (microphonePatcher)
        microphonePatcher.forceUpdateTransportationOptions();
}

export default definePlugin({
    name: "Downmix",
    description: "Forces discord to downmix voice audio to mono.",
    dependencies: ["BetterMicrophone"],
    authors: [Devs.desu],

    settings,
    start() {
        valueDownmix = settings.store.downmix ? "0" : "1";
        update();
    },
    stop() {
        removeSettingsPanelButton("downmix");
        update();
    },
});
