#!/usr/bin/env node
// Finds methods named like a Unity message (Update, Start, OnEnable, ...) whose parameters Unity does not allow,
// in classes Unity runs. C# compiles them, but Unity logs "Script error (X): Update() can not take parameters".
//
//   node tools/check-unity-messages.js [folder]    folder: default "Pocketplanet/Assets"
//
// Prints one line per offender and exits 1, or exits 0. Takes seconds and needs no Unity; tools/run-tests runs it first.
const fs = require("fs");
const path = require("path");

const BEHAVIOUR = "MonoBehaviour";
const ASSET = "ScriptableObject";
const INSPECTOR = "Editor";
const WINDOW = "EditorWindow";

const UNITY_BASES = {
  MonoBehaviour: BEHAVIOUR, UIBehaviour: BEHAVIOUR, Graphic: BEHAVIOUR, MaskableGraphic: BEHAVIOUR, Selectable: BEHAVIOUR,
  BaseInputModule: BEHAVIOUR, BaseRaycaster: BEHAVIOUR,
  ScriptableObject: ASSET, StateMachineBehaviour: ASSET, ScriptableRendererFeature: ASSET, ScriptableRendererData: ASSET,
  RenderPipelineAsset: ASSET, VolumeComponent: ASSET, OpenXRFeature: ASSET, ScriptableSingleton: ASSET, PlayableAsset: ASSET,
  Editor: INSPECTOR, ScriptedImporterEditor: INSPECTOR, AssetImporterEditor: INSPECTOR,
  EditorWindow: WINDOW, ScriptableWizard: WINDOW,
};

const words = text => text.trim().split(/\s+/);
const LIFETIME = words("Awake OnEnable OnDisable OnDestroy OnValidate Reset");
const NO_PARAMETERS = {
  [BEHAVIOUR]: words(`Start Update LateUpdate FixedUpdate OnGUI OnDrawGizmos OnDrawGizmosSelected OnApplicationQuit
    OnMouseDown OnMouseUp OnMouseUpAsButton OnMouseEnter OnMouseExit OnMouseOver OnMouseDrag
    OnBecameVisible OnBecameInvisible OnPreRender OnPostRender OnPreCull OnRenderObject OnWillRenderObject
    OnAnimatorMove OnTransformChildrenChanged OnTransformParentChanged OnBeforeTransformParentChanged
    OnRectTransformDimensionsChange OnCanvasGroupChanged OnCanvasHierarchyChanged OnDidApplyAnimationProperties
    OnParticleSystemStopped OnParticleTrigger OnParticleUpdateJobScheduled`),
  [ASSET]: [],
  [INSPECTOR]: words("OnSceneGUI OnInspectorGUI CreateInspectorGUI HasPreviewGUI"),
  [WINDOW]: words(`Update OnGUI CreateGUI OnFocus OnLostFocus OnHierarchyChange OnProjectChange OnSelectionChange
    OnInspectorUpdate OnBecameVisible OnBecameInvisible ModifierKeysChanged`),
};

const OPTIONAL_PARAMETERS = new Map(Object.entries({
  OnApplicationFocus: "bool", OnApplicationPause: "bool", OnAnimatorIK: "int", OnJointBreak: "float", OnJointBreak2D: "Joint2D",
  OnParticleCollision: "GameObject", OnControllerColliderHit: "ControllerColliderHit",
  OnCollisionEnter: "Collision", OnCollisionStay: "Collision", OnCollisionExit: "Collision",
  OnCollisionEnter2D: "Collision2D", OnCollisionStay2D: "Collision2D", OnCollisionExit2D: "Collision2D",
  OnTriggerEnter: "Collider", OnTriggerStay: "Collider", OnTriggerExit: "Collider",
  OnTriggerEnter2D: "Collider2D", OnTriggerStay2D: "Collider2D", OnTriggerExit2D: "Collider2D",
}));

const blank = text => text.replace(/[^\n]/g, " ");
const COMMENTS_AND_LITERALS =
  /\/\/[^\n]*|\/\*[\s\S]*?\*\/|"""[\s\S]*?"""|(?:\$@|@\$|@)"(?:""|[^"])*"|\$?"(?:\\.|[^"\\\n])*"|'(?:\\.[^'\n]*|[^'\\\n])'|^[ \t]*#[^\n]*/gm;

function* filesUnder(folder) {
  for (const entry of fs.readdirSync(folder, { withFileTypes: true })) {
    const full = path.join(folder, entry.name);
    if (entry.isDirectory()) yield* filesUnder(full);
    else if (entry.name.endsWith(".cs")) yield full;
  }
}

function splitTopLevel(text) {
  const parts = [""];
  let depth = 0;
  for (const c of text) {
    if ("<([{".includes(c)) depth++;
    if (">)]}".includes(c)) depth--;
    if (c === "," && depth === 0) parts.push("");
    else parts[parts.length - 1] += c;
  }
  return parts.map(part => part.trim()).filter(Boolean);
}

const simpleName = type => type.replace(/<[\s\S]*$/, "").split(/\.|::/).pop().trim();

function bodyEnd(code, open) {
  let depth = 0;
  for (let i = open; i < code.length; i++) {
    if (code[i] === "{") depth++;
    if (code[i] === "}" && --depth === 0) return i;
  }
  return code.length;
}

function withoutNestedBlocks(code, open, end) {
  let depth = 0;
  let own = "";
  for (let i = open + 1; i < end; i++) {
    if (code[i] === "}") depth--;
    own += depth === 0 || code[i] === "\n" ? code[i] : " ";
    if (code[i] === "{") depth++;
  }
  return own;
}

function classesIn(file) {
  const code = fs.readFileSync(file, "utf8").replace(COMMENTS_AND_LITERALS, blank);
  const declaration = /\bclass\s+(\w+)\s*(?:<[^{:]*?>)?\s*(?::([^{]*?))?(?:\bwhere\b[^{]*)?\{/g;
  return [...code.matchAll(declaration)].map(match => {
    const open = match.index + match[0].length - 1;
    return {
      file,
      name: match[1],
      bases: splitTopLevel(match[2] || "").map(simpleName),
      members: withoutNestedBlocks(code, open, bodyEnd(code, open)),
      firstLine: code.slice(0, open + 1).split("\n").length,
    };
  });
}

function kindFinder(classes) {
  const bases = new Map();
  for (const { name, bases: own } of classes) bases.set(name, [...(bases.get(name) || []), ...own]);
  return function kindsOf(name, seen = new Set()) {
    if (seen.has(name)) return new Set();
    seen.add(name);
    if (UNITY_BASES[name] && !bases.has(name)) return new Set([UNITY_BASES[name]]);
    return new Set((bases.get(name) || []).flatMap(base => [...kindsOf(base, seen)]));
  };
}

function methodsIn({ members, firstLine }) {
  const method = /([\w>\]?)]\s+)(\w+)\s*(?:<[^()]*?>)?\s*\(((?:[^()]|\([^()]*\))*)\)\s*(?=\{|=>|;|where\b)/g;
  return [...members.matchAll(method)]
    .map(match => {
      const at = match.index + match[1].length;
      const before = members.slice(0, at);
      const head = before.slice(Math.max(...[..."{};"].map(c => before.lastIndexOf(c))) + 1);
      return { name: match[2], parameters: splitTopLevel(match[3]), head, line: firstLine + before.split("\n").length - 1 };
    })
    .filter(({ head }) => !/=|\b(new|return|await|override)\s/.test(head.replace(/\[[^\]]*\]/g, "")));
}

const typeOf = parameter => simpleName(parameter.replace(/\[[^\]]*\]\s*/g, "").replace(/\s*=[\s\S]*$/, "").replace(/\s+\w+$/, ""));

function problemWith({ name, parameters }, kinds) {
  if (parameters.length === 0) return null;
  if (LIFETIME.includes(name) || [...kinds].some(kind => NO_PARAMETERS[kind].includes(name))) return "can not take parameters";
  const allowed = kinds.has(BEHAVIOUR) && OPTIONAL_PARAMETERS.get(name);
  if (allowed && (parameters.length > 1 || typeOf(parameters[0]) !== allowed)) return `can only take one ${allowed}`;
  return null;
}

const root = process.argv[2] || path.join(__dirname, "..", "Pocketplanet", "Assets");
const classes = [...filesUnder(root)].flatMap(classesIn);
const kindsOf = kindFinder(classes);
const unityClasses = classes.map(type => ({ type, kinds: kindsOf(type.name) })).filter(({ kinds }) => kinds.size > 0);
if (unityClasses.length === 0) {
  console.log(`Unity messages: no Unity classes found under ${root}; wrong folder?`);
  process.exit(2);
}

const offenders = unityClasses.flatMap(({ type, kinds }) =>
  methodsIn(type)
    .map(method => ({ method, problem: problemWith(method, kinds) }))
    .filter(({ problem }) => problem)
    .map(({ method, problem }) =>
      `  ${path.relative(root, type.file).replace(/\\/g, "/")}:${method.line}: ${type.name}.${method.name}(${method.parameters.join(", ")}) ` +
      `is a Unity message and ${problem}; give the method another name`));

offenders.forEach(line => console.log(line));
console.log(`Unity messages: ${unityClasses.length} Unity classes checked, ${offenders.length} wrong`);
process.exit(offenders.length ? 1 : 0);
