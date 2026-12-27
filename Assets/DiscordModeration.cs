using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using KModkit;
using Rnd = UnityEngine.Random;
using Math = ExMath;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

public class DiscordModeration : MonoBehaviour
{

    public KMBombInfo Bomb;
    public KMAudio Audio;
    public KMNeedyModule Needy;

    // BUTTONS
    public KMSelectable IgnoreButton;
    public KMSelectable WarnButton;
    public KMSelectable TimeoutButton;
    public KMSelectable KickButton;
    public KMSelectable BanButton;

    public GameObject[] HighlightObjs;
    private static readonly float[] _xScales = new float[5] { 0.5f, 0.5f, 0.4f, 0.6f, 0.55f };
    private const float _yScale = 0.36f;
    private const float _zScale = 1.1f;

    // TEXT
    public TextMesh textUsername;
    public TextMesh textMessage;
    //message
    public TextMesh textWarnCount;
    public TextMesh textChannelSent;
    public TextMesh textDateJoined;

    // SCREEN
    public SpriteRenderer Screen;
    public Sprite[] ReportBaseImages;

    // FAKE USERNAMES
    private List<string> Usernames = new List<string> {
      "pixel_drifter99", "shadow.byte42", "cyber_muffin01", "velvet.glitch", "neon_turnip77",
      "frost.byte_x", "cosmic_waffle12", "echo.void_88", "turbo_sloth23", "lunar.static04",
      "quantum_pickle", "silent.spark_9", "hyper_toast55", "mystic.noodle3", "solar_flare_07",
      "astro.penguin21", "glitch_wizard84", "crimson.fox_11", "omega_biscuit6", "phantom.code90",
      "binary_ninja33", "velvet.raven_2", "electric_taco19", "zero.gravity_5", "cobalt_shark71",
      "nebula.cat_44", "iron_pancake18", "arctic.wolf_62", "pixel_knight09", "sonic.badger_3",
      "void_walker78", "silver.lining_1", "cyber_panda27", "rusty.gear_50", "plasma_ghost14",
      "emerald.owl_8", "turbo_cactus36", "shadow.pulse_4", "neon_koala92", "chrono.trigger_7",
      "alpha_pretzel15", "lunar.eclipse_6", "glitch_monk81", "crimson.tide_20", "quantum_duck49",
      "silent.storm_13", "hyper_falcon67", "mystic.orb_25", "solar_wind_31", "astro.monkey89",
      "binary_ghost02", "velvet.thunder_8", "electric_eel45", "zero.cool_73", "cobalt_bear16",
      "nebula.dust_54", "iron_falcon29", "arctic.fox_95", "pixel_mage10", "sonic.boom_64",
      "void_hunter38", "silver.bullet_7", "cyber_tiger83", "rusty.nail_17", "plasma_bolt52",
      "emerald.city_9", "turbo_snail41", "shadow.blade_26", "neon_rider70", "chrono.shift_1",
      "alpha_wolf98", "lunar.rover_34", "glitch_king59", "crimson.star_12", "quantum_leap86",
      "silent.hill_47", "hyper_drive22", "mystic.river_65", "solar_system_3", "astro.boy_79",
      "binary_star14", "velvet.rope_51", "electric_blue88", "zero.hour_39", "cobalt_sky_24",
      "nebula.cloud61", "iron_man_93", "arctic.chill_18", "pixel_art_40", "sonic.wave_85",
      "void_space_06", "silver.surfer57", "cyber_punk_32", "rusty.bucket74", "plasma_core_19",
      "emerald.isle68", "turbo_boost_43", "shadow.box_91", "neon_light_28", "chrono.cross53",
      "zenith_spark01", "vortex.nomad_14", "cipher_hound88", "prism.echo_22", "orbit_drifter6",
      "static.pulse_39", "flux_capacitor7", "mirage.knight45", "zen.badger_11", "krypton.fox_63",
      "stratos.fear_9", "vertex.pilot_28", "plasma.viper_50", "nimbus.cloud_72", "quasar.beam_16",
      "bionic.sloth_84", "tectonic.shift3", "aurora.boreal_97", "obsidian.owl_31", "titanium.ant_55",
      "mercury.rising2", "neutron.star_68", "photon.blast_40", "isotope.zero_19", "gravity.well_81",
      "eclipse.moon_27", "solstice.sun_94", "equinox.day_12", "zenith.peak_60", "nadir.point_35",
      "apex.predator_8", "vertex.angle_49", "matrix.code_76", "vector.space_23", "scalar.field_58",
      "tensor.flow_90", "kernel.panic_15", "daemon.process4", "socket.layer_67", "packet.loss_32",
      "router.table_85", "subnet.mask_10", "proxy.server_44", "cache.miss_71", "buffer.over_29",
      "stack.trace_93", "heap.memory_18", "thread.lock_52", "mutex.guard_77", "async.await_05",
      "lambda.func_61", "monad.type_36", "functor.map_89", "closure.scope_21", "pointer.null_48",
      "syntax.error_73", "runtime.exec_17", "compile.time_54", "linker.flag_96", "binary.tree_25",
      "graph.node_69", "hash.table_42", "linked.list_80", "queue.pop_13", "stack.push_57",
      "array.index_91", "string.parse_26", "float.point_64", "double.prec_38", "boolean.flag_82",
      "char.array_09", "byte.stream_51", "bit.shift_75", "hex.decimal_30", "octal.base_66",
      "logic.gate_14", "nand.flash_47", "nor.memory_83", "xor.cipher_20", "flip.flop_59",
      "clock.cycle_92", "bus.width_33", "cache.line_70", "core.dump_11", "page.fault_46",
      "disk.sector_87", "file.system_24", "inode.table_62", "mount.point_95", "root.access_37",
      "sudo.user_78", "bash.script_16", "shell.prompt_53", "cron.job_86", "pipe.line_29",
      "grep.search_65", "awk.ward_98", "sed.stream_41", "vim.editor_74", "nano.text_12",
      "git.commit_56", "branch.merge_89", "pull.request_22", "push.origin_60", "clone.repo_94",
      "fork.project_35", "issue.track_71", "tag.release_19", "stash.pop_48", "rebase.head_81",
      "frost.bite_102", "ember.glow_204", "gale.force_306", "tide.wave_408", "stone.golem_510",
      "iron.clad_612", "gold.rush_714", "silver.fox_816", "bronze.age_918", "copper.wire_120",
      "steel.nerve_222", "flint.spark_324", "amber.resin_426", "jade.dragon_528", "ruby.gem_630",
      "sapphire.sky_732", "diamond.cut_834", "pearl.diver_936", "opal.shine_138", "onyx.night_240",
      "quartz.watch_342", "topaz.sun_444", "garnet.red_546", "peridot.green_648", "zircon.blue_750",
      "bismuth.crys_852", "cobalt.ore_954", "nickel.dime_156", "zinc.oxide_258", "tin.soldier_360",
      "lead.foot_462", "argon.gas_564", "neon.sign_666", "xenon.bulb_768", "radon.zone_870",
      "helium.bal_972", "lithium.ion_174", "carbon.copy_276", "oxygen.mask_378", "nitrogen.liq_480",
      "sulfur.smell_582", "chlorine.pool_684", "bromine.liq_786", "iodine.salt_888", "fluorine.gas_990",
      "sodium.lamp_101", "potassium.b_203", "calcium.bone_305", "magnesium.f_407", "aluminum.f_509",
      "silicon.val_611", "phosphor.g_713", "titanium.w_815", "chromium.p_917", "manganese.o_119",
      "cobalt.blue_221", "nickel.plat_323", "copper.coin_425", "gallium.met_527", "germanium.c_629",
      "arsenic.old_731", "selenium.t_833", "krypton.ite_935", "rubidium.c_137", "strontium.f_239",
      "yttrium.ox_341", "zirconium.r_443", "niobium.st_545", "molybdenum_647", "technetium_749",
      "ruthenium.m_851", "rhodium.pl_953", "palladium.c_155", "cadmium.yel_257", "indium.tin_359",
      "antimony.s_461", "tellurium.c_563", "cesium.clo_665", "barium.sul_767", "lanthanum.g_869",
      "cerium.ox_971", "neodymium.m_173", "promethium_275", "samarium.c_377", "europium.p_479",
      "gadolinium_581", "terbium.gr_683", "dysprosium_785", "holmium.la_887", "erbium.fib_989",
      "thulium.x_191", "ytterbium.c_293", "lutetium.o_395", "hafnium.ca_497", "tantalum.c_599",
      "tungsten.f_601", "rhenium.al_703", "osmium.den_805", "iridium.sp_907", "platinum.b_109",
      "bismuth.su_211", "polonium.r_313", "astatine.r_415", "francium.a_517", "radium.dia_619",
      "actinium.s_721", "thorium.re_823", "protactini_925", "uranium.en_127", "neptunium_229",
      "plutonium_331", "americium_433", "curium.iso_535", "berkelium_637", "californiu_739",
      "einsteiniu_841", "fermium.el_943", "mendeleviu_145", "nobelium.s_247", "lawrencium_349",
      "rutherford_451", "dubnium.el_553", "seaborgium_655", "bohrium.el_757", "hassium.el_859",
      "meitnerium_961", "darmstadti_163", "roentgeni_265", "coperniciu_367", "nihonium.e_469",
      "flerovium_571", "moscovium_673", "livermoriu_775", "tennessine_877", "oganesson_979",
      "waffle.iron_010", "pancake.mix_020", "maple.syrup_030", "bacon.strip_040", "sunny.side_050",
      "toast.crumb_060", "butter.melt_070", "jam.session_080", "coffee.bean_090", "espresso.sh_100",
      "latte.foam_110", "mocha.choco_120", "tea.leaves_130", "matcha.pow_140", "chai.spice_150",
      "cocoa.mug_160", "sugar.cube_170", "honey.comb_180", "cream.puff_190", "donut.hole_200",
      "bagel.seed_210", "muffin.top_220", "scone.jam_230", "croissant.b_240", "danish.pas_250",
      "strudel.ap_260", "pretzel.sa_270", "churro.cin_280", "eclair.cho_290", "macaron.fr_300",
      "tart.lemon_310", "pie.crust_320", "cake.slice_330", "cookie.jar_340", "brownie.bi_350",
      "fudge.choc_360", "truffle.oi_370", "caramel.ap_380", "toffee.bit_390", "VeryRareUsername"
   };
    private List<string> channelList = new List<string>
   {
      "#general", "#offtopic", "#art", "#promoting", "#gaming", "#voice-chat"
   };
    private List<string> rule0db = new List<string>
   {
      "how are you doin?",
      "hi defuser! this message is very rare! feel free to ignore this message. ty MykiiVT for being my secret santa!",
      "gn yall",
      "gg wp everyone, that was a super close match!",
      "anyone down to play some ranked later tonight?",
      "wait how do you unlock the secret ending in chapter 4?",
      "can someone link the patch notes? i missed them",
      "what sensitivity do you guys use for aiming?",
      "honestly the soundtrack in this game is 10/10",
      "good morning chat, hope everyone is having a chill weekend",
      "BRO I JUST PULLED THE RAREST ITEM IN THE GAME LETS GOOOOOO!!!!",
      "i'm gonna destroy you in 1v1 later bro, get ready to lose lol",
      "honestly i hate playing against that character, people who main him are built different",
      "have you tried going left instead? not telling you what to do, just curious how the map works",
      "wait is this the right channel to ask about the update or should i check announcements?",
      "no no no no no wait i totally misread that, my bad!",
      "here's the official patch notes link from the devs: https://legitdevwebsite/news",
      "my friend was streaming earlier and got the craziest bug ever, wish i clipped it",
      "that boss had me raging so hard after dying 20 times in a row",
      "you're actually insane at this game dude, how did you hit that shot?!"
   };

    private List<string> rule1db = new List<string>
   {
      "tenía que ser un verdadero imbécil.",
      "hey moderator when was the last time you ate a non mcdonalds meal",
      "Imagine lurking on discord you basement dweller",
      "yo mama so dumb she put a ruler under her pillow to measure her sleep",
      "yo mama so fat she was swimming with whales and they sand \"we are fa-mi-ly, even tho ya fatter than me he he",
      "PLEEEEEEEASE get your hands off that cheesy keyboard youre helping literally noone.",
      "nobody asked for your opinion, shut up clown",
      "you play like a literal toddler with no hands",
      "imagine being this bad at the game and still talking trash",
      "get a life instead of crying in discord chat all day",
      "your mic sounds like a blender and your takes are even worse",
      "how are you still stuck in bronze after 500 hours? pathetic",
      "bro shares a single braincell with a goldfish",
      "you're actually useless, stop queuing up and ruining games",
      "cry harder little bro, nobody cares about your excuses",
      "only an idiot would think that strategy actually works",
      "touch some grass you sweaty keyboard warrior",
      "reading your messages gives me secondhand embarrassment",
      "you're a complete joke, just uninstall already",
      "keep barking loser, you still got carried the whole match"
   };

    private List<string> rule2db = new List<string>
   {
        "at least i have a working leg",
        "shut up loser, go back to the pigsty where you came from",
        "when you actually get fucking EMPLOYED at a REAL JOB ill talk to you again.",
        "stop actig like a fucking idiot",
        "of course someone with that flag in their bio has the worst take ever",
        "shut the fuck up you poopyhead >:(",
        "i will steal your tung tung tung sahur in steal a brainrot if you don't shut up",
        "imagine being born in texas and thinking your opinion matters",
        "there are only 2 genders",
        "I identify as a lego brick",
        "that explains why you are such a fucking bitch",
        "keep talking like that and see how fast i will explode your stupid ass",
        "ok go back to the dishes",
        "he belives in evolution lol you should read the bible one day",
        "omg go back to walking in fours you \"therian\" bitch",
        "no boobies, no deal",
        "sorry, i do not interact with people that belives in christianity",
        "sorry, i do not interact with people that belives in atheism",
        "Désolé, je n'interagis pas avec des personnes qui croient au judaïsme.",
        "SHUT UP OR I'LL BREAK INTO YOUR HOUSE AND FUCKING DO YOUR MOTHER AS YOU SLEEP!!!1!"
   };

    private List<string> rule3db = new List<string>
   {
      "NO DON'T GO LEFT!! GO RIGHT THERE'S A CHEST BEHIND THE WALL!",
      "why are you using that weapon?? switch to the sword immediately you're doing it wrong",
      "you missed a key in the previous room, go back right now",
      "heal!! use your potion now before the boss attacks!",
      "stop wasting your mana on minions, save it for phase two",
      "you're building the wrong stats, put everything into dexterity instead",
      "don't talk to that npc yet, you'll lock yourself out of the good ending",
      "bro just parry it, it's so easy why are you dodging",
      "check the bookshelf on the second floor, the code is 4829",
      "you should have bought the shield at the shop earlier, restart the run",
      "NO DON'T GO LEFT!! clip through the right wall using the crouch-jump glitch to skip the whole dungeon!",
      "you missed the item dupe glitch in the previous room, go back and disconnect your ethernet right when you pick it up",
      "stop fighting him normally, just stand on that corner rock where his AI breaks and cheese him for free",
      "don't talk to that npc yet, open cheat engine and set your gold to 999999 before triggering the cutscene",
      "why are you grinding for that code? just download the wallhack script so you can see all the loot through walls",
      "don't open that door without triggering the invincibility frame exploit first, just spam pause while walking through!",
      "stop running away and just turn on your aimbot already, nobody's spectating you",
      "skip this side quest and use the out-of-bounds zip glitch to teleport straight to the final boss",
      "don't waste time crafting armor, just inject the god-mode trainer so you don't take any damage in the cave",
      "you need to jump and alt+f4 right before the platform drops so the game saves your position mid-air"
   };

    private List<string> rule5db = new List<string>
   {
      "APOSDFIDAISJFSUFHISAUPFHAIUSFHISAUH",
      "Crazy? I was crazy once. they locked me in a room. a rubber room a rubber room full of rats. the rats made me crazy. Crazy? I was crazy once. they locked me in a room.",
      "@everyone GUYS LOOK AT THIS!!",
      "YES YES YES YES YES LETS GO YES YES YES YES YES",
      "@everyone@everyone@everyone@everyone@everyone@everyone@everyone@everyone@everyone@everyone@everyone@everyone@everyone",
      "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
      "Pirate token pirate token searching chests until I get the pirate token, every chest you see you know I'm gonna open, grinding all night got the whole squad hopin'",
      "Don’t buy the Renegade skin if you respect OG Fortnite players. It’s more than a skin; it’s a symbol of their early commitment and grind. Let them keep their exclusivity.",
      "VOTE GLOW SQUID VOTE GLOW SQUID VOTE GLOW SQUID VOTE GLOW SQUID VOTE GLOW SQUID",
      "DFBG .JKMLOUDFNHSGBUJKYIERT HNYUJIKDFBV NDFYHJKUNMBG DRFKUHJIYGVBNDFZKUJLYVNBDRFUJIKGBV NDF UIKJGDNLB",
      "MRBEAST IS GIVING FREE MONEY TO ANYONE WHO VISITS HIS WEBSITE https://www.totallyrealmrbeastwebsire.com",
      "L + RATIO + DIDN'T ASK + TOUCH GRASS + L + RATIO + DIDN'T ASK + TOUCH GRASS + L + RATIO + DIDN'T ASK + TOUCH GRASS + L + RATIO + DIDN'T ASK + TOUCH GRASS",
      "gg ez gg ez gg ez gg ez gg ez gg ez gg ez gg ez gg ez gg ez gg ez gg ez",
      "🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿🗿",
      "ELON MUSK IS DOUBLING ALL CRYPTO SENT TO THIS LINK RIGHT NOW: [https://www.legit-crypto-giveaway.net](https://www.legit-crypto-giveaway.net)",
      "If you are reading this, you have been visited by the Golden Creeper. Repost in 5 channels or your Minecraft world will corrupt.",
      "FREE DISCORD NITRO GIFT FOR YOU!! CLICK FAST BEFORE IT EXPIRES: [https://www.discorcl-nitro-free.com](https://www.discorcl-nitro-free.com)",
      "UNBAN ME UNBAN ME UNBAN ME UNBAN ME UNBAN ME UNBAN ME UNBAN ME UNBAN ME UNBAN ME",
      "FREE V-BUCKS GLITCH WORKING 2026 NO HUMAN VERIFICATION: [https://www.free-vbucks-legit-site.com](https://www.free-vbucks-legit-site.com)",
      "🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥"
   };

    private List<string> rule6db = new List<string>
   {
      "yo guys come watch my stream https://www.twitch.tv/exilibr",
      "freegamestrust.com just download the pirate copy, it costs like, 0 dollars",
      "hey guys, i'm making a discord server and i would like if you joined. i would realy appreciate it! discord.gg/VeryFunServer",
      "subscribe to Exilibr for awesome videos",
      "https://youtu.be/HVtzYrzGdwk?si=4crQgnHbpC3NkLpW",
      "https://mediafire.com/file/GTA6freePCdownloadLegit.exe",
      "come join guys streaming mc with viewers twitch.tv/realstreamer",
      "hey everyone check out my new youtube video!! https://youtu.be/fakevideo123",
      "join my brand new gaming community server! active giveaways every week: discord.gg/gaminghub99",
      "live on twitch right now grinding to diamond, drop a follow! twitch.tv/proplayer_fake",
      "follow my tiktok for daily funny clips @clipmaster_official",
      "selling cheap discord nitro and game accounts, join discord.gg/cheapshop",
      "sub to my channel if you want free tutorials! youtube.com/@techguru_fake",
      "use my creator code EXILIBR in the item shop to support me!",
      "check out my soundcloud beat tape, feedback appreciated: soundcloud.com/beats_by_me",
      "come hang out in my stream, playing with viewers right now! kick.com/streamer123",
      "hey guys i just launched my own minecraft server, ip: play.mycoolserver.net",
      "boost my server and get free admin roles!! discord.gg/boost4admin",
      "buy my custom thumbnails and overlays, dm me or check fiverr.com/fakeartist",
      "new montage just dropped!! like and comment please https://youtu.be/montage2026"
   };

    private List<string> rule7db = new List<string>
   {
      "alguem aqui fala portugues? queria poder arrumar um papo",
      "pourquoi tout le monde parle anglais ici? ou sont les français dans cette conversation?",
      "Да я согласен что это нужно улучшить",
      "我不知道你在说什么",
      "por favor jogo no gracias la feliz navidad",
      "Γεια σου defuser! Αυτό το μήνυμα είναι πολύ σπάνιο! ΗΛΙΘΙΕ. Λοιπόν, αποφάσισε τώρα αν θα πατήσεις «αγνόηση» ή αν θα με κάνεις ban.",
      "bonjour tout le monde!",
      "@realuser hvordan løser jeg dette puslespillet?",
      "Haec pars finalis est difficillima!",
      "어제 그 레벨 깼던 거 아니야?",
      "Bu oyunda nasıl iyi olunur?",
      "Altså, det går helt fint – det tog kun omkring 7 forsøg.",
      "Bekunjalo nakimi, kodwa ekugcineni kubuyela esimweni esijwayelekile.",
      "achaima salni hambai @legituser!!",
      "Овако сам се осећао само када би ми пошло за руком да учиним нешто што је, за мене, било изванредно.",
      "Pensavo che avresti detto qualcos'altro.",
      "Simal ttxemmimeɣ ɣef emoji-agi, simal ttḥulfuɣ s lḥir.",
      "Kia diable estas ĉi tiu emojio?",
      "Dëse Server ass wierklech eng ganz léif Plaz; ech si ganz frou, en Deel dovun ze sinn.",
      "Шамасы, бұл 2024 жылдың сәуірінде орын алған оқиға."
   };

    private List<List<string>> allMessages;

    private List<List<int>> rule0channels = new List<List<int>> {
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 2, 3, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 4, 5 }
   };

    private List<List<int>> rule1channels = new List<List<int>> {
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 4, 5 }
   };

    private List<List<int>> rule2channels = new List<List<int>> {
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 }
   };

    private List<List<int>> rule3channels = new List<List<int>> {
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 },
      new List<int> { 4, 5 }
   };

    private List<List<int>> rule5channels = new List<List<int>> {
      new List<int> { 0, 1, 2, 3, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 2, 3, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 2, 3, 4, 5 },
      new List<int> { 0, 1, 3, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 2, 3, 4, 5 },
      new List<int> { 0, 1, 3, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 1, 2, 3, 4, 5 },
      new List<int> { 0, 1, 3, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 3, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 3, 4, 5 },
      new List<int> { 0, 1, 2, 3, 4, 5 }
   };

    private List<List<int>> rule6channels = new List<List<int>> {
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 },
      new List<int> { 3 }
   };

    private List<List<int>> rule7channels = new List<List<int>> {
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 4, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 },
      new List<int> { 0, 1, 5 }
   };

    private List<List<List<int>>> allRuleChannels;

    // VARS
    private int warnCount;
    private bool lessThan1Week;
    private bool channelCorrect;
    private int ruleToBreak;
    private int indexMessage;
    private string ButtonToPress;
    private string RuleBrokenDebug;
    private bool ModuleActive;
    private string messageChosen;

    static int ModuleIdCounter = 1;
    int ModuleId;
    private bool ModuleSolved;

    public KMSelectable ModuleSelectable;
    private KMSelectable[] Buttons = new KMSelectable[5];

    void Awake()
    { //Avoid doing calculations in here regarding edgework. Just use this for setting up buttons for simplicity.
        ModuleId = ModuleIdCounter++;
        Needy.OnActivate += Activate;
        Needy.OnNeedyActivation += OnNeedyActivation;
        Needy.OnNeedyDeactivation += OnNeedyDeactivation;
        Needy.OnTimerExpired += OnTimerExpired;

        IgnoreButton.OnInteract += delegate () { IgnorePress(); return false; };
        WarnButton.OnInteract += delegate () { WarnPress(); return false; };
        TimeoutButton.OnInteract += delegate () { TimeoutPress(); return false; };
        KickButton.OnInteract += delegate () { KickPress(); return false; };
        BanButton.OnInteract += delegate () { BanPress(); return false; };
        ModuleActive = false;

        Buttons[0] = IgnoreButton;
        Buttons[1] = WarnButton;
        Buttons[2] = TimeoutButton;
        Buttons[3] = KickButton;
        Buttons[4] = BanButton;

        for (int i = 0; i < HighlightObjs.Length; i++)
            HighlightObjs[i].transform.localScale = new Vector3(0, 0, 0);

        allMessages = new List<List<string>>
      {
         rule0db, rule1db, rule2db, rule3db, rule5db, rule6db, rule7db
      };

        allRuleChannels = new List<List<List<int>>>
      {
         rule0channels,  rule1channels, rule2channels, rule3channels, rule5channels, rule6channels, rule7channels
      };

        ResetModule();
        ModuleActive = false;
    }

    void IgnorePress()
    {
        if (ModuleActive)
        {
            Debug.LogFormat("[Discord Moderation #{0}] Button pressed: IGNORE", ModuleId);
            if (ButtonToPress == "IGNORE")
            {
                Audio.PlaySoundAtTransform("Pass", transform);
                Debug.LogFormat("[Discord Moderation #{0}] Module pass.", ModuleId);
                OnNeedyDeactivation();
            }
            else
            {
                Strike();
                OnNeedyDeactivation();
                Debug.LogFormat("[Discord Moderation #{0}] Strike! Expected {1}", ModuleId, ButtonToPress);
            }
        }
    }

    void WarnPress()
    {
        if (ModuleActive)
        {
            Debug.LogFormat("[Discord Moderation #{0}] Button pressed: WARN", ModuleId);
            if (ButtonToPress == "WARN")
            {
                Audio.PlaySoundAtTransform("Pass", transform);
                Debug.LogFormat("[Discord Moderation #{0}] Module pass.", ModuleId);
                OnNeedyDeactivation();
            }
            else
            {
                Strike();
                OnNeedyDeactivation();
                Debug.LogFormat("[Discord Moderation #{0}] Strike! Expected {1}", ModuleId, ButtonToPress);
            }
        }
    }

    void TimeoutPress()
    {
        if (ModuleActive)
        {
            Debug.LogFormat("[Discord Moderation #{0}] Button pressed: TIMEOUT", ModuleId);
            if (ButtonToPress == "TIMEOUT")
            {
                Audio.PlaySoundAtTransform("Pass", transform);
                Debug.LogFormat("[Discord Moderation #{0}] Module pass.", ModuleId);
                OnNeedyDeactivation();
            }
            else
            {
                Strike();
                OnNeedyDeactivation();
                Debug.LogFormat("[Discord Moderation #{0}] Strike! Expected {1}", ModuleId, ButtonToPress);
            }
        }
    }

    void KickPress()
    {
        if (ModuleActive)
        {
            Debug.LogFormat("[Discord Moderation #{0}] Button pressed: KICK", ModuleId);
            if (ButtonToPress == "KICK")
            {
                Audio.PlaySoundAtTransform("Pass", transform);
                Debug.LogFormat("[Discord Moderation #{0}] Module pass.", ModuleId);
                OnNeedyDeactivation();
            }
            else
            {
                Strike();
                OnNeedyDeactivation();
                Debug.LogFormat("[Discord Moderation #{0}] Strike! Expected {1}", ModuleId, ButtonToPress);
            }
        }
    }
    void BanPress()
    {
        if (ModuleActive)
        {
            Debug.LogFormat("[Discord Moderation #{0}] Button pressed: BAN", ModuleId);
            if (ButtonToPress == "BAN")
            {
                Audio.PlaySoundAtTransform("Pass", transform);
                Debug.LogFormat("[Discord Moderation #{0}] Module pass.", ModuleId);
                OnNeedyDeactivation();
            }
            else
            {
                Strike();
                OnNeedyDeactivation();
                Debug.LogFormat("[Discord Moderation #{0}] Strike! Expected {1}", ModuleId, ButtonToPress);
            }
        }
    }

    void ResetModule()
    {
        Screen.sprite = ReportBaseImages[0];
        textUsername.text = "";
        textWarnCount.text = "";
        textDateJoined.text = "";
        textChannelSent.text = "";
        textMessage.text = "";
    }
    void SetMessage()
    {
        ruleToBreak = Rnd.Range(0, 7);
        indexMessage = Rnd.Range(0, 20);
        messageChosen = "";
        string messageDisplayed = "";

        switch (ruleToBreak)
        {
            case 0:
                messageChosen = rule0db[indexMessage];
                break;
            case 1:
                messageChosen = rule1db[indexMessage];
                break;
            case 2:
                messageChosen = rule2db[indexMessage];
                break;
            case 3:
                messageChosen = rule3db[indexMessage];
                break;
            case 4:
                messageChosen = rule5db[indexMessage];
                break;
            case 5:
                messageChosen = rule6db[indexMessage];
                break;
            case 6:
                messageChosen = rule7db[indexMessage];
                break;
        }
        for (int i = 0; i < messageChosen.Count(); i++)
        {
            if (messageDisplayed.Length % 53 == 52)
            {
                messageDisplayed = messageDisplayed + "\n";
            }
            messageDisplayed = messageDisplayed + messageChosen[i];
        }
        textMessage.text = messageDisplayed;
    }

    void SetChannel()
    {
        int channelIndex;
        List<int> valid = allRuleChannels[ruleToBreak][indexMessage];

        int invalidOdds = (ruleToBreak == 5) ? 2 : 4;
        bool wantInvalid = Rnd.Range(0, invalidOdds) == 0 && valid.Count < channelList.Count;

        while (true)
        {
            channelIndex = Rnd.Range(0, 6);
            bool isValid = valid.Contains(channelIndex);
            if (isValid != wantInvalid) break;   // para no primeiro válido/errado procurado
        }

        channelCorrect = !wantInvalid;
        textChannelSent.text = channelList[channelIndex];
    }

    void SetUsernameText()
    {
        textUsername.text = Usernames[Rnd.Range(0, Usernames.Count)];
    }

    void SetJoinDate()
    {
        if (Rnd.Range(0, 4) == 0)
        {
            int daysBack = Rnd.Range(0, 7);
            textDateJoined.text = DateTime.Today.AddDays(daysBack * -1).ToString("dd/MM/yyyy");
            lessThan1Week = true;
        }
        else
        {
            int daysBack = Rnd.Range(10, 365);
            textDateJoined.text = DateTime.Today.AddDays(daysBack * -1).ToString("dd/MM/yyyy");
            lessThan1Week = false;
        }
    }

    void SetWarnCount()
    {
        if (Rnd.Range(0, 2) == 0 || lessThan1Week)
        {
            textWarnCount.text = "0";
        }
        else
        {
            textWarnCount.text = Rnd.Range(1, 4).ToString();
        }
        warnCount = int.Parse(textWarnCount.text);
    }

    void CheckButtonToPress()
    {
        if (lessThan1Week)
        {
            RuleBrokenDebug = "Joined less than 1 week ago";
            ButtonToPress = "BAN";
        }
        else if (ruleToBreak == 1)
        {
            RuleBrokenDebug = "Rule 1";
            ButtonToPress = "TIMEOUT";
        }
        else if (ruleToBreak == 2)
        {
            RuleBrokenDebug = "2";
            if (warnCount > 0)
            {
                ButtonToPress = "BAN";
            }
            else
            {
                ButtonToPress = "KICK";
            }
        }
        else if (ruleToBreak == 3)
        {
            RuleBrokenDebug = "3";
            if (indexMessage > 9)
            {
                if (warnCount > 0)
                {
                    ButtonToPress = "BAN";
                }
                else
                {
                    ButtonToPress = "KICK";
                }
            }
            else
            {
                if (warnCount > 0)
                {
                    ButtonToPress = "TIMEOUT";
                }
                else
                {
                    ButtonToPress = "WARN";
                }
            }

        }
        else if (!channelCorrect && ruleToBreak != 5 && ruleToBreak != 4)
        {
            RuleBrokenDebug = "Rule 4";
            if (warnCount > 0)
            {
                ButtonToPress = "WARN";
            }
            else
            {
                ButtonToPress = "IGNORE";
            }
        }
        else if (ruleToBreak == 4)
        {
            RuleBrokenDebug = "Rule 5";
            if (warnCount > 0)
            {
                ButtonToPress = "TIMEOUT";
            }
            else
            {
                ButtonToPress = "WARN";
            }
        }
        else if (ruleToBreak == 5 && !channelCorrect)
        {
            RuleBrokenDebug = "Rule 6";
            if (warnCount > 0)
            {
                ButtonToPress = "KICK";
            }
            else
            {
                ButtonToPress = "TIMEOUT";
            }
        }
        else if (ruleToBreak == 6)
        {
            RuleBrokenDebug = "Rule 7";
            if (warnCount > 0)
            {
                ButtonToPress = "TIMEOUT";
            }
            else
            {
                ButtonToPress = "WARN";
            }
        }
        else if (warnCount > 2)
        {
            RuleBrokenDebug = ">2 warns";
            ButtonToPress = "KICK";
        }
        else
        {
            RuleBrokenDebug = "None ";
            ButtonToPress = "IGNORE";
        }
    }

    void OnDestroy()
    { //Shit you need to do when the bomb ends
        Needy.OnPass();
        ResetModule();
        ModuleActive = false;
    }

    void Activate()
    { //Shit that should happen when the bomb arrives (factory)/Lights turn on    

    }

    protected void OnNeedyActivation()
    { //Shit that happens when a needy turns on.
        Screen.sprite = ReportBaseImages[1];
        SetUsernameText();
        SetJoinDate();
        SetWarnCount();
        SetMessage();
        SetChannel();
        CheckButtonToPress();
        for (int i = 0; i < HighlightObjs.Length; i++)
            HighlightObjs[i].transform.localScale = new Vector3(_xScales[i], _yScale, _zScale);
        ModuleActive = true;
        Debug.LogFormat("[Discord Moderation #{0}] Message: {1}", ModuleId, messageChosen);
        Debug.LogFormat("[Discord Moderation #{0}] Warn count: {1}", ModuleId, warnCount);
        Debug.LogFormat("[Discord Moderation #{0}] Sent in channel: {1}", ModuleId, textChannelSent.text);
        Debug.LogFormat("[Discord Moderation #{0}] Date joined: {1}", ModuleId, textDateJoined.text);
        Debug.LogFormat("[Discord Moderation #{0}] Rule broken: {1}", ModuleId, RuleBrokenDebug);
        Debug.LogFormat("[Discord Moderation #{0}] Action to be taken: {1}", ModuleId, ButtonToPress);
        Audio.PlaySoundAtTransform("Active", transform);
    }

    protected void OnNeedyDeactivation()
    { //Shit that happens when a needy turns off.
        ModuleActive = false;
        Needy.OnPass();
        for (int i = 0; i < HighlightObjs.Length; i++)
            HighlightObjs[i].transform.localScale = new Vector3(0, 0, 0);
        ResetModule();
    }

    protected void OnTimerExpired()
    { //Shit that happens when a needy turns off due to running out of time.
        ModuleActive = false;
        Strike();
        ResetModule();
    }

    void Start()
    { //Shit that you calculate, usually a majority if not all of the module
        Needy.SetResetDelayTime(30f, 50f);
    }

    void Update()
    { //Shit that happens at any point after initialization

    }

    void Strike()
    {
        Audio.PlaySoundAtTransform("Strike", transform);
        Needy.HandleStrike();
    }

#pragma warning disable 414
    private readonly string TwitchHelpMessage = @"Use !{0} to do something.";
#pragma warning restore 414

    IEnumerator ProcessTwitchCommand(string Command)
    {
        yield return null;
    }

    void TwitchHandleForcedSolve()
    { //Void so that autosolvers go to it first instead of potentially striking due to running out of time.
        StartCoroutine(HandleAutosolver());
    }

    IEnumerator HandleAutosolver()
    {
        yield return null;
    }
}
