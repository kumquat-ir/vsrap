// This file is generated, do not edit!
// Instead see templates/MapData.template.cs, <apworld>/logic/items.lisp, <apworld>/logic/regions.lisp, and <apworld>/logic/locations.lisp

using System;
using System.Collections.Generic;

namespace vsrap;

public class MapData {
    private static Dictionary<(int, int), Func<bool>> LOCATION_CONDITIONS = new() {
        {%- for pos, rules in location_rules.items() %}
        [({{ pos[0]|int }}, {{ pos[1]|int }})] = () =>
        {%- for rule in rules %}
            {{ rule or "true" }}{% if not loop.last %} ||{% endif %}
        {%- endfor %},
        {%- endfor %}
    };

    private static Dictionary<(int, int), Func<bool>> LOCATION_COMPLETION = new() {
        {%- for pos, ids in location_completion.items() %}
        [({{ pos[0]|int }}, {{ pos[1]|int }})] = () =>
        {%- for id, include in ids.items() %} (found({{ id }})
        {%- if include %} || option("{{include}}", false){%- endif %})
        {%- if not loop.last %} &&{%- endif %}
        {%- endfor %},
        {%- endfor %}
    };

    private static Dictionary<string, Func<bool>> REGION_CONDITIONS = new() {
        {%- for name, connections in region_data.items() %}
        ["{{ name }}"] = () =>
        {%- if connections|length > 0 %}
        {%- for region, rule in connections.items() %}
            (region("{{ region }}") && ({{ rule or "true" }}))
            {%- if not loop.last %} ||{%- endif %}
        {%- endfor %},
        {%- else %} true,
        {%- endif %}
        {%- endfor %}
    };

    private static Dictionary<(string, string), Func<bool>> ENTRANCE_CONDITIONS = new() {
        {%- for entrance, rule in entrances.items() %}
        [{{ entrance }}] = () =>
            {{ rule or "true" }},
        {%- endfor %}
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
