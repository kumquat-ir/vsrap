// This file is generated, do not edit!
// Instead see templates/MapData.template.cs, <apworld>/logic/items.lisp, <apworld>/logic/regions.lisp, and <apworld>/logic/locations.lisp

using System;
using System.Collections.Generic;

namespace vsrap;

public class MapData {
    private static Dictionary<(int, int), Func<bool>> LOCATION_CONDITIONS = new() {
        [(22, 18)] = () =>
            !found(100) && region("Ship") && true,
        [(16, 20)] = () =>
            !found(101) && region("Ship") && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))),
        [(18, 21)] = () =>
            !found(102) && region("Above First Puzzle") && true,
        [(10, 17)] = () =>
            !found(103) && region("Power Area") && true,
        [(18, 9)] = () =>
            !found(104) && region("Wall Run Area") && true,
        [(26, 13)] = () =>
            !found(105) && region("Spin Dodge Area") && true,
        [(23, 24)] = () =>
            !found(106) && region("Mountain Chamber") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (entrance(("Above First Puzzle", "Mountain Chamber")) || (entrance(("Ship", "Mountain Water Run")) && entrance(("Mountain Water Run", "Mountain Chamber"))))),
        [(12, 25)] = () =>
            !found(107) && region("Lower Floatlands") && true,
        [(14, 18)] = () =>
            !found(108) && region("Griger") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (option("require_boss_cards", false) || (Vars.creatureCardFound(21)))) ||
            !found(220) && region("Griger") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) && (option("require_boss_cards", false) || (Vars.creatureCardFound(21)))),
        [(32, 10)] = () =>
            !found(109) && region("Warehouse") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.VIRUS))) ||
            !found(116) && region("Warehouse") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.VIRUS))),
        [(2, 11)] = () =>
            !found(110) && region("Underwater") && (Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)) ||
            !found(218) && region("Underwater") && (Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)),
        [(15, 27)] = () =>
            !found(111) && region("Solatia Run") && true,
        [(30, 3)] = () =>
            !found(112) && region("Hot Water Area") && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)),
        [(29, 30)] = () =>
            !found(113) && region("Upper Mountain") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)) || ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)) && (option("hard_logic", true) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))))),
        [(7, 18)] = () =>
            !found(114) && region("Power Area") && region("Power Area"),
        [(28, 22)] = () =>
            !found(115) && region("Orb C") && true,
        [(22, 21)] = () =>
            !found(117) && region("Mountain Water Run") && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)),
        [(9, 17)] = () =>
            !found(201) && region("Power Area") && region("Power Area"),
        [(13, 22)] = () =>
            !found(202) && region("Ship") && true,
        [(21, 17)] = () =>
            !found(203) && region("Past First Puzzle") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (option("hard_logic", true) || (Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)))),
        [(16, 16)] = () =>
            !found(204) && region("Griger's Base (Right)") && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)),
        [(20, 16)] = () =>
            !found(205) && region("Past First Puzzle") && true,
        [(25, 18)] = () =>
            !found(206) && region("First Puzzle Solution") && true,
        [(14, 23)] = () =>
            !found(207) && region("Ship") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)) || ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN)))),
        [(19, 18)] = () =>
            !found(208) && region("Past First Puzzle") && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)),
        [(2, 13)] = () =>
            !found(209) && region("Beach") && true,
        [(16, 11)] = () =>
            !found(210) && region("Griger's Base (Powerless Room)") && true,
        [(5, 17)] = () =>
            !found(211) && region("Above Orb A") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)) || (entrance(("Under Beach", "Above Orb A")) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            !found(212) && region("Above Orb A") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)) || (entrance(("Under Beach", "Above Orb A")) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        [(9, 24)] = () =>
            !found(213) && region("Left of Ship") && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)),
        [(3, 19)] = () =>
            !found(214) && region("Beach") && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)),
        [(11, 30)] = () =>
            !found(215) && region("Upper Floatlands") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE))),
        [(9, 28)] = () =>
            !found(216) && region("Orb B") && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)),
        [(30, 16)] = () =>
            !found(217) && region("Mountain Fall") && (Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)),
        [(14, 30)] = () =>
            !found(219) && region("Right Floatlands") && true,
        [(14, 28)] = () =>
            !found(221) && region("Solatia") && true,
        [(25, 30)] = () =>
            !found(222) && region("Upper Mountain") && (region("Ship") && region("First Puzzle Solution") && region("Past First Puzzle") && region("Endoplanetary Shield") && region("Power Area") && region("Griger's Base (Top)") && region("Underwater") && region("Orb A") && region("Claw Bounce Area") && region("Floatlands Entry") && region("Solatia Run") && region("Mountain Chamber") && region("Mountain Fall") && region("Warehouse") && (entrance(("Warehouse", "Hot Water Area")) && entrance(("Hot Water Area", "Endoplanetary Shield")) && entrance(("Endoplanetary Shield", "Past First Puzzle"))) && region("Mountaintop")) ||
            !found(407) && option("add_physical", true) && region("Upper Mountain") && true,
        [(32, 12)] = () =>
            !found(223) && region("Orb D") && true ||
            !found(411) && option("add_physical", true) && region("Orb D") && true,
        [(11, 20)] = () =>
            !found(224) && region("Ship") && (Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)),
        [(15, 21)] = () =>
            !found(300) && option("add_ambushes", true) && region("Ship") && true,
        [(21, 20)] = () =>
            !found(301) && option("add_ambushes", true) && region("Ship") && true,
        [(10, 16)] = () =>
            !found(302) && option("add_ambushes", true) && region("Power Area") && true,
        [(6, 18)] = () =>
            !found(303) && option("add_ambushes", true) && region("Under Beach") && true,
        [(24, 14)] = () =>
            !found(304) && option("add_ambushes", true) && region("Pre-Spin Dodge") && true,
        [(17, 14)] = () =>
            !found(305) && option("add_ambushes", true) && region("Griger's Base (Right)") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT)))),
        [(14, 11)] = () =>
            !found(306) && option("add_ambushes", true) && region("Griger's Base (Bottom Left)") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT)))),
        [(5, 8)] = () =>
            !found(307) && option("add_ambushes", true) && region("Underwater") && true,
        [(12, 9)] = () =>
            !found(308) && option("add_ambushes", true) && region("Claw Bounce Area") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT)))),
        [(12, 27)] = () =>
            !found(309) && option("add_ambushes", true) && region("Floatlands Ambush") && true,
        [(20, 19)] = () =>
            !found(400) && option("add_physical", true) && region("Ship") && true,
        [(23, 14)] = () =>
            !found(401) && option("add_physical", true) && region("Pre-Spin Dodge") && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))),
        [(9, 30)] = () =>
            !found(402) && option("add_physical", true) && region("Upper Floatlands") && true,
        [(31, 8)] = () =>
            !found(403) && option("add_physical", true) && region("Warehouse") && true,
        [(7, 21)] = () =>
            !found(404) && option("add_physical", true) && region("Left of Ship") && true,
        [(9, 14)] = () =>
            !found(405) && option("add_physical", true) && region("Griger's Base (Left)") && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)),
        [(29, 22)] = () =>
            !found(406) && option("add_physical", true) && region("Mountain Fall") && true,
        [(6, 10)] = () =>
            !found(408) && option("add_physical", true) && region("Orb A") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))),
        [(10, 28)] = () =>
            !found(409) && option("add_physical", true) && region("Orb B") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || entrance(("Upper Floatlands", "Orb B")) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))),
        [(26, 22)] = () =>
            !found(410) && option("add_physical", true) && region("Orb C") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)) || (option("hard_logic", true) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        [(24, 36)] = () =>
            region("Mountaintop") && true,
    };

    private static Dictionary<(int, int), Func<bool>> LOCATION_COMPLETION = new() {
        [(22, 18)] = () => (found(100)),
        [(16, 20)] = () => (found(101)),
        [(18, 21)] = () => (found(102)),
        [(10, 17)] = () => (found(103)),
        [(18, 9)] = () => (found(104)),
        [(26, 13)] = () => (found(105)),
        [(23, 24)] = () => (found(106)),
        [(12, 25)] = () => (found(107)),
        [(14, 18)] = () => (found(108)) && (found(220)),
        [(32, 10)] = () => (found(109)) && (found(116)),
        [(2, 11)] = () => (found(110)) && (found(218)),
        [(15, 27)] = () => (found(111)),
        [(30, 3)] = () => (found(112)),
        [(29, 30)] = () => (found(113)),
        [(7, 18)] = () => (found(114)),
        [(28, 22)] = () => (found(115)),
        [(22, 21)] = () => (found(117)),
        [(9, 17)] = () => (found(201)),
        [(13, 22)] = () => (found(202)),
        [(21, 17)] = () => (found(203)),
        [(16, 16)] = () => (found(204)),
        [(20, 16)] = () => (found(205)),
        [(25, 18)] = () => (found(206)),
        [(14, 23)] = () => (found(207)),
        [(19, 18)] = () => (found(208)),
        [(2, 13)] = () => (found(209)),
        [(16, 11)] = () => (found(210)),
        [(5, 17)] = () => (found(211)) && (found(212)),
        [(9, 24)] = () => (found(213)),
        [(3, 19)] = () => (found(214)),
        [(11, 30)] = () => (found(215)),
        [(9, 28)] = () => (found(216)),
        [(30, 16)] = () => (found(217)),
        [(14, 30)] = () => (found(219)),
        [(14, 28)] = () => (found(221)),
        [(25, 30)] = () => (found(222)) && (found(407) || option("add_physical", false)),
        [(32, 12)] = () => (found(223)) && (found(411) || option("add_physical", false)),
        [(11, 20)] = () => (found(224)),
        [(15, 21)] = () => (found(300) || option("add_ambushes", false)),
        [(21, 20)] = () => (found(301) || option("add_ambushes", false)),
        [(10, 16)] = () => (found(302) || option("add_ambushes", false)),
        [(6, 18)] = () => (found(303) || option("add_ambushes", false)),
        [(24, 14)] = () => (found(304) || option("add_ambushes", false)),
        [(17, 14)] = () => (found(305) || option("add_ambushes", false)),
        [(14, 11)] = () => (found(306) || option("add_ambushes", false)),
        [(5, 8)] = () => (found(307) || option("add_ambushes", false)),
        [(12, 9)] = () => (found(308) || option("add_ambushes", false)),
        [(12, 27)] = () => (found(309) || option("add_ambushes", false)),
        [(20, 19)] = () => (found(400) || option("add_physical", false)),
        [(23, 14)] = () => (found(401) || option("add_physical", false)),
        [(9, 30)] = () => (found(402) || option("add_physical", false)),
        [(31, 8)] = () => (found(403) || option("add_physical", false)),
        [(7, 21)] = () => (found(404) || option("add_physical", false)),
        [(9, 14)] = () => (found(405) || option("add_physical", false)),
        [(29, 22)] = () => (found(406) || option("add_physical", false)),
        [(6, 10)] = () => (found(408) || option("add_physical", false)),
        [(10, 28)] = () => (found(409) || option("add_physical", false)),
        [(26, 22)] = () => (found(410) || option("add_physical", false)),
    };

    private static Dictionary<string, Func<bool>> REGION_CONDITIONS = new() {
        ["Ship"] = () => true,
        ["First Puzzle Solution"] = () =>
            (region("Ship") && (((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))))) ||
            (region("Spin Dodge Area") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Past First Puzzle"] = () =>
            (region("Ship") && (true)) ||
            (region("Above Wall Run") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))))) ||
            (region("Endoplanetary Shield") && (((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (option("hard_logic", true) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))))),
        ["Above First Puzzle"] = () =>
            (region("Ship") && ((((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) || (Vars.abilityKnown(Decryptor.ID.WALL_RUN))))) ||
            (region("Mountain Chamber") && (true)),
        ["Power Area"] = () =>
            (region("Ship") && (((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))))) ||
            (region("After Griger") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))))) ||
            (region("Under Beach") && (true)),
        ["Pre-Spin Dodge"] = () =>
            (region("Past First Puzzle") && ((region("Power Area") || (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))))) ||
            (region("Spin Dodge Area") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Spin Dodge Area"] = () =>
            (region("First Puzzle Solution") && ((true && option("hard_logic", true)))) ||
            (region("Pre-Spin Dodge") && (true)),
        ["Griger"] = () =>
            (region("After Griger") && ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)))) ||
            (region("Griger's Base (Top)") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["After Griger"] = () =>
            (region("Ship") && ((Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)))) ||
            (region("Power Area") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER))))) ||
            (region("Griger") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER))))),
        ["Claw Bounce Area"] = () =>
            (region("Wall Run Area") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Griger's Base (Bottom Right)") && ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Orb A") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)))),
        ["Wall Run Area"] = () =>
            (region("Claw Bounce Area") && ((((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))))) ||
            (region("Above Wall Run") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE))))),
        ["Above Wall Run"] = () =>
            (region("Past First Puzzle") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))))) ||
            (region("Wall Run Area") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Griger's Base (Top)"] = () =>
            (region("Past First Puzzle") && (((region("Power Area") && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))) || ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE))))) ||
            (region("Griger") && (true)) ||
            (region("Griger's Base (Central)") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Griger's Base (Central)"] = () =>
            (region("Griger's Base (Top)") && (true)) ||
            (region("Griger's Base (Left)") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW))))) ||
            (region("Griger's Base (Bottom Right)") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW))))) ||
            (region("Griger's Base (Bottom Left)") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW))))),
        ["Griger's Base (Right)"] = () =>
            (region("Griger's Base (Central)") && (((((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))) || ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER)))))),
        ["Griger's Base (Left)"] = () =>
            (region("Griger's Base (Central)") && ((((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || ((Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)))) && ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW)))))) ||
            (region("Above Orb A") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN)))),
        ["Griger's Base (Bottom Right)"] = () =>
            (region("Claw Bounce Area") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW))))) ||
            (region("Above Wall Run") && ((((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE))) && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST))))) ||
            (region("Griger's Base (Central)") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))) || ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))))))) ||
            (region("Griger's Base (Powerless Room)") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Griger's Base (Bottom Left)"] = () =>
            (region("Griger's Base (Central)") && ((((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER))) || ((((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))) && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT)))))))) ||
            (region("Griger's Base (Powerless Room)") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER))))),
        ["Griger's Base (Powerless Room)"] = () =>
            (region("Griger's Base (Bottom Right)") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (entrance(("After Griger", "Griger")) || entrance(("Claw Bounce Area", "Griger's Base (Bottom Right)")) || entrance(("Griger's Base (Left)", "Griger's Base (Central)")) || entrance(("Above Wall Run", "Griger's Base (Bottom Right)")) || (entrance(("Past First Puzzle", "Griger's Base (Top)")) && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))))) ||
            (region("Griger's Base (Bottom Left)") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (entrance(("After Griger", "Griger")) || entrance(("Claw Bounce Area", "Griger's Base (Bottom Right)")) || entrance(("Griger's Base (Left)", "Griger's Base (Central)")) || entrance(("Above Wall Run", "Griger's Base (Bottom Right)")) || (entrance(("Past First Puzzle", "Griger's Base (Top)")) && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))))),
        ["Left of Ship"] = () =>
            (region("Ship") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Under Beach"] = () =>
            (region("Power Area") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Above Orb A") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)))),
        ["Beach"] = () =>
            (region("Left of Ship") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER))))) ||
            (region("Under Beach") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Underwater") && ((Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)))),
        ["Underwater"] = () =>
            (region("Beach") && (((((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT)))) || (Vars.abilityKnown(Decryptor.ID.STRIP_SUIT))))) ||
            (region("Orb A") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Orb A"] = () =>
            (region("Claw Bounce Area") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)))) ||
            (region("Underwater") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Above Orb A") && (true)),
        ["Above Orb A"] = () =>
            (region("Griger's Base (Left)") && (((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))) ||
            (region("Under Beach") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER)))) ||
            (region("Orb A") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Endoplanetary Shield"] = () =>
            (region("Past First Puzzle") && (((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))))) ||
            (region("Hot Water Area") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN)))),
        ["Hot Water Area"] = () =>
            (region("Endoplanetary Shield") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) || Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)) && ((Vars.abilityKnown(Decryptor.ID.HEAT_RESIST) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))) ||
            (region("Warehouse") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)))),
        ["Warehouse"] = () =>
            (region("Hot Water Area") && (((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && ((Vars.abilityKnown(Decryptor.ID.HEAT_RESIST) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))) ||
            (region("Mountain Fall") && ((Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)))),
        ["Orb D"] = () =>
            (region("Warehouse") && ((Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)))),
        ["Floatlands Entry"] = () =>
            (region("Left of Ship") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Upper Floatlands") && (true)) ||
            (region("Orb B") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Floatlands Ambush") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Upper Floatlands"] = () =>
            (region("Floatlands Entry") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (region("Power Area") || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))) ||
            (region("Orb B") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)))))) ||
            (region("Right Floatlands") && ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Lower Floatlands"] = () =>
            (region("Floatlands Entry") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Orb B") && (true)) ||
            (region("Floatlands Ambush") && ((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) || Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)))),
        ["Orb B"] = () =>
            (region("Floatlands Entry") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Upper Floatlands") && (true)) ||
            (region("Lower Floatlands") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Floatlands Ambush") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) || Vars.abilityKnown(Decryptor.ID.SPEED_BOOST))))),
        ["Floatlands Ambush"] = () =>
            (region("Orb B") && (true)) ||
            (region("Right Floatlands") && (true)) ||
            (region("Solatia Run") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)))),
        ["Right Floatlands"] = () =>
            (region("Upper Floatlands") && (((Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && ((option("hard_logic", true) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) || Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))) ||
            (region("Floatlands Ambush") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN)))),
        ["Solatia"] = () =>
            (region("Right Floatlands") && ((((region("Upper Floatlands") && region("Lower Floatlands") && region("Floatlands Entry") && region("Power Area")) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST))) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (option("require_boss_cards", false) || (Vars.creatureCardFound(22)))))),
        ["Solatia Run"] = () =>
            (region("Floatlands Ambush") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)))) ||
            (region("Solatia") && (true)) ||
            (region("Upper Mountain") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)))),
        ["Upper Mountain"] = () =>
            (region("Solatia Run") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)))) ||
            (region("Mountain Chamber") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))) ||
            (region("Mountain Fall") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Mountain Chamber"] = () =>
            (region("Above First Puzzle") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))))) ||
            (region("Upper Mountain") && (true)) ||
            (region("Mountain Water Run") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))))),
        ["Mountain Water Run"] = () =>
            (region("Ship") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)))) ||
            (region("Mountain Chamber") && (true)) ||
            (region("Orb C") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN)))),
        ["Orb C"] = () =>
            (region("Mountain Chamber") && (((Vars.abilityKnown(Decryptor.ID.STRIP_SUIT)) || (option("hard_logic", true) && (Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE)))))) ||
            (region("Mountain Fall") && (true)),
        ["Mountain Fall"] = () =>
            (region("Upper Mountain") && (true)) ||
            (region("Orb C") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        ["Mountaintop"] = () =>
            (region("Upper Mountain") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (entrance(("Warehouse", "Hot Water Area")) && entrance(("Hot Water Area", "Endoplanetary Shield")) && entrance(("Endoplanetary Shield", "Past First Puzzle"))) && region("Orb A") && region("Orb B") && region("Orb C") && region("Orb D")))),
    };

    private static Dictionary<(string, string), Func<bool>> ENTRANCE_CONDITIONS = new() {
        [("Ship", "Mountain Water Run")] = () =>
            region("Ship") && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)),
        [("Past First Puzzle", "Griger's Base (Top)")] = () =>
            region("Past First Puzzle") && ((region("Power Area") && (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE))) || ((Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_BREAKS_CLAW))) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE))),
        [("Above First Puzzle", "Mountain Chamber")] = () =>
            region("Above First Puzzle") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))),
        [("After Griger", "Griger")] = () =>
            region("After Griger") && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW)),
        [("Claw Bounce Area", "Griger's Base (Bottom Right)")] = () =>
            region("Claw Bounce Area") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW))),
        [("Above Wall Run", "Griger's Base (Bottom Right)")] = () =>
            region("Above Wall Run") && (((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE) && Vars.abilityKnown(Decryptor.ID.SPIN_DOUBLE))) && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST))),
        [("Griger's Base (Left)", "Griger's Base (Central)")] = () =>
            region("Griger's Base (Left)") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) || Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) && (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW))),
        [("Under Beach", "Above Orb A")] = () =>
            region("Under Beach") && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.SPEED_BOOST_EARLIER)),
        [("Endoplanetary Shield", "Past First Puzzle")] = () =>
            region("Endoplanetary Shield") && ((Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN)) && ((Vars.abilityKnown(Decryptor.ID.CHARGE_SHOT)) || (Vars.abilityKnown(Decryptor.ID.ENERGY_CLAW) && Vars.abilityKnown(Decryptor.ID.CLAW_BREAKS_CHARGE_SHOT))) && (option("hard_logic", true) || (Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)))),
        [("Hot Water Area", "Endoplanetary Shield")] = () =>
            region("Hot Water Area") && (Vars.abilityKnown(Decryptor.ID.WALL_RUN)),
        [("Warehouse", "Hot Water Area")] = () =>
            region("Warehouse") && (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST)),
        [("Upper Floatlands", "Orb B")] = () =>
            region("Upper Floatlands") && true,
        [("Mountain Water Run", "Mountain Chamber")] = () =>
            region("Mountain Water Run") && ((Vars.abilityKnown(Decryptor.ID.WALL_RUN) && Vars.abilityKnown(Decryptor.ID.SPIN_DODGE)) || (Vars.abilityKnown(Decryptor.ID.SPEED_BOOST) && Vars.abilityKnown(Decryptor.ID.WALL_RUN))),
    };

    private static Dictionary<(int, int), bool> locations = new();
    private static Dictionary<(int, int), bool> locations_completed = new();
    private static Dictionary<string, bool> regions = new();
    private static Dictionary<(string, string), bool> entrances = new();

    private static Stack<string> regionStack = new();

    private static bool region(string name) {
        if (!regions.ContainsKey(name)) {
            if (regionStack.Contains(name)) {
                return false;
            }

            regionStack.Push(name);
            regions[name] = REGION_CONDITIONS[name]();
            regionStack.Pop();
        }

        return regions[name];
    }

    private static bool entrance((string, string) name) {
        if (!entrances.ContainsKey(name)) {
            entrances[name] = ENTRANCE_CONDITIONS[name]();
        }

        return entrances[name];
    }

    public static bool locationReachable((int, int) pos) {
        if (!locations.ContainsKey(pos)) {
            locations[pos] = LOCATION_CONDITIONS[pos]();
        }

        return locations[pos];
    }

    public static bool locationCompleted((int, int) pos) {
        if (!locations_completed.ContainsKey(pos)) {
            locations_completed[pos] = LOCATION_COMPLETION[pos]();
        }

        return locations_completed[pos];
    }

    private static bool option(string name, object val) {
        return Convert.ChangeType(APSession.options[name], val.GetType()).Equals(val);
    }

    private static bool found(long id) {
        return APSession.currentSave.checkedLocations.Contains(id);
    }

    public static void invalidate() {
        locations.Clear();
        locations_completed.Clear();
        regions.Clear();
        entrances.Clear();
    }

    public static IEnumerable<(int, int)> allLocations() {
        return LOCATION_COMPLETION.Keys;
    }
}
