using UnityEngine;

namespace ChemistryGame
{
    /// <summary>A classmate's own haircut on the shared body, one of <see cref="PlayerAppearance.HairStyles"/>, so that the room shows who the portrait shows.</summary>
    public sealed class NpcHair : MonoBehaviour
    {
        private const int Curls = 3;
        private SpriteRenderer body; private int style;
        /// <summary>0: the short hair of the shared body.</summary>
        public static int Style(string id) => id == "elene" ? Curls : 0;

        public static void Attach(SpriteRenderer body, string id)
        {
            if (Style(id) == 0) return; var self = body.gameObject.AddComponent<NpcHair>(); self.body = body; self.style = Style(id); self.LateUpdate();
        }
        /// <summary>After the animator, which puts a frame of the shared body back.</summary>
        private void LateUpdate() { if (body.sprite != null) body.sprite = PlayerAppearance.StyleFrame(body.sprite, style); }
    }
}
