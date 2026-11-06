// GerenciadorDeBatalha.cs
// Decks vêm de fora: player via Globais.deckPlayer, inimigo via DadosInimigo.deck
// Tudo logado via Debug.Log — conecte TextMeshPro depois.
// Teclas: esquerda/direita = selecionar | cima = pré-visualizar/jogar | baixo = fechar prévia
// E = passar turno

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GerenciadorDeBatalha : MonoBehaviour
{
    // ── referências visuais (mantidas do original) ─────────────────────────
    public SpriteRenderer foto_inimigo;
    public TextMeshProUGUI texto_vida_guaxo;
    public TextMeshProUGUI texto_vida_coringa;
    public Animator anim_inimigo;
    public Animator anim_guaxo;
    public SpriteRenderer espada;
    public Sprite[] fotos_da_espada;

    // ── estado ─────────────────────────────────────────────────────────────
    public enum EstadoDaBatalha { INICIO, TURNO_PLAYER, TURNO_INIMIGO, VITORIA, DERROTA }
    public EstadoDaBatalha estadoatual;

    // ── stats do inimigo ───────────────────────────────────────────────────
    [Header("Inimigo")]
    private int vida_inimigo;
    public int vida_atual_inimigo;

    // ── stats do Guaxo ─────────────────────────────────────────────────────
    [Header("Guaxo")]
    public int vida_guaxo   = 30;
    public int vida_atual_guaxo;

    // ── mana ───────────────────────────────────────────────────────────────
    private int manaMax_player = 1;
    private int mana_player    = 1;
    private int manaMax_ia     = 1;
    private int mana_ia        = 1;
    private int turno          = 0;

    // ── marcadores ─────────────────────────────────────────────────────────
    private Dictionary<Marcador,int> marcadores_inimigo = new()
        {{Marcador.Semente,0},{Marcador.Mel,0},{Marcador.Bolha,0},{Marcador.Fogo,0},{Marcador.Gelo,0},{Marcador.Voodoo,0},{Marcador.Pedra,0}};
    private Dictionary<Marcador,int> marcadores_player  = new()
        {{Marcador.Semente,0},{Marcador.Mel,0},{Marcador.Bolha,0},{Marcador.Fogo,0},{Marcador.Gelo,0},{Marcador.Voodoo,0},{Marcador.Pedra,0}};

    // ── escudo ─────────────────────────────────────────────────────────────
    private int escudo_player  = 0;
    private int escudo_inimigo = 0;

    // ── decks / mãos ───────────────────────────────────────────────────────
    private List<CartaDados> deck_player  = new();
    private List<CartaDados> mao_player   = new();
    private List<CartaDados> lixo_player  = new();

    private List<CartaDados> deck_ia      = new();
    private List<CartaDados> mao_ia       = new();
    private List<CartaDados> lixo_ia      = new();

    [Header("Teste - cartas iniciais do jogador")]
    [Tooltip("Cartas adicionadas temporariamente ao deck desta batalha. Elas não são salvas no deck global.")]
    public CartaDados[] cartasIniciaisTeste;

    [Header("Interface - mão do jogador")]
    [Tooltip("Arraste SlotCarta_1, SlotCarta_2, SlotCarta_3 e SlotCarta_4 nesta ordem.")]
    public Image[] slotsMaoPlayer;
    public CardHandLayout layoutMaoPlayer;
    public CardPreviewController cardPreview;
    private int cartaSelecionada;
    private bool cartaEmPreVisualizacao;

    // ══════════════════════════════════════════════════════════════════════
    //  START
    // ══════════════════════════════════════════════════════════════════════
    void Start()
    {
        // ── carrega inimigo ────────────────────────────────────────────────
        if (Globais.inimigo != null)
        {
            if (foto_inimigo != null) foto_inimigo.sprite = Globais.inimigo.spriteCombate;
            if (anim_inimigo  != null) anim_inimigo.runtimeAnimatorController = Globais.inimigo.animatorInimigo;
            vida_inimigo   = Globais.inimigo.vidaMaxima;

            // deck do inimigo vem do asset DadosInimigo
            if (Globais.inimigo.deck != null && Globais.inimigo.deck.Length > 0)
            {
                foreach (var c in Globais.inimigo.deck)
                    if (c != null) deck_ia.Add(c);
                Debug.Log($"[DECK IA] {deck_ia.Count} cartas carregadas de '{Globais.inimigo.nome}'.");
            }
            else
            {
                Debug.LogWarning($"[DECK IA] '{Globais.inimigo.nome}' não tem cartas no deck! A IA passará os turnos sem atacar.");
            }
        }
        else
        {
            vida_inimigo   = 30;
            Debug.LogWarning("[GLOBAIS] Nenhum inimigo em Globais.inimigo — usando valores padrão.");
        }

        vida_atual_inimigo   = vida_inimigo;
        vida_atual_guaxo     = vida_guaxo;

        // ── deck do player vem das cartas coletadas no mapa ────────────────
        if (Globais.deckPlayer != null && Globais.deckPlayer.Count > 0)
        {
            foreach (var c in Globais.deckPlayer)
                if (c != null) deck_player.Add(c);
            Debug.Log($"[DECK PLAYER] {deck_player.Count} cartas no deck.");
        }
        else
        {
            Debug.LogWarning("[DECK PLAYER] Nenhuma carta coletada ainda! Colete cartas no mapa.");
        }

        if (cartasIniciaisTeste != null)
        {
            foreach (var carta in cartasIniciaisTeste)
            {
                if (carta != null)
                    deck_player.Add(carta);
            }

            Debug.Log($"[DECK TESTE] {cartasIniciaisTeste.Length} cartas iniciais configuradas.");
        }

        // ── embaralha e compra abertura ────────────────────────────────────
        Embaralhar(deck_player);
        Embaralhar(deck_ia);
        Comprar(mao_player, deck_player, lixo_player, 3);
        Comprar(mao_ia,     deck_ia,     lixo_ia,     3);

        estadoatual = EstadoDaBatalha.TURNO_PLAYER;
        IniciarTurnoPlayer();
    }

    // ══════════════════════════════════════════════════════════════════════
    //  UPDATE
    // ══════════════════════════════════════════════════════════════════════
    void Update()
    {
        // ── UI legada ──────────────────────────────────────────────────────
        if (Globais.inimigo != null && texto_vida_coringa != null)
        {
            float pI = Mathf.Max(0f,(float)vida_atual_inimigo / vida_inimigo) * 100f;
            texto_vida_coringa.text = $"{Globais.inimigo.nome}: {pI:0}%";
        }
        if (texto_vida_guaxo != null)
        {
            float pP = Mathf.Max(0f,(float)vida_atual_guaxo / vida_guaxo) * 100f;
            texto_vida_guaxo.text = $"GUAXO: {pP:0}%";
        }
        AtualizarEspada();

        if (estadoatual != EstadoDaBatalha.TURNO_PLAYER) return;

        if (Input.GetKeyDown(KeyCode.LeftArrow)) SelecionarCarta(cartaSelecionada - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow)) SelecionarCarta(cartaSelecionada + 1);
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
            FecharPreVisualizacao();
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (cartaEmPreVisualizacao)
                TentarJogarCarta(cartaSelecionada);
            else
                AbrirPreVisualizacao();
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
            FecharPreVisualizacao();
        if (Input.GetKeyDown(KeyCode.Return))
            TentarJogarCarta(cartaSelecionada);
        if (Input.GetKeyDown(KeyCode.A))
            AtacarComEspada();

        if (Input.GetKeyDown(KeyCode.E)) PassarTurno();
    }

    // ══════════════════════════════════════════════════════════════════════
    //  TURNO DO PLAYER
    // ══════════════════════════════════════════════════════════════════════
    void IniciarTurnoPlayer()
    {
        turno++;
        manaMax_player = Mathf.Min(10, turno);
        mana_player    = manaMax_player;

        TickQueimando(marcadores_inimigo, ref vida_atual_inimigo, "inimigo");
        if (ChecarFimDeBatalha()) return;

        Comprar(mao_player, deck_player, lixo_player, 1);

        Debug.Log($"\n[TURNO {turno}] ======= SEU TURNO =======");
        Debug.Log($"Mana: {mana_player}/{manaMax_player}");
        AtualizarMaoVisual();
        ImprimirMao();
    }

    void TentarJogarCarta(int index)
    {
        if (index >= mao_player.Count)
        { Debug.Log($"[CARTA] Slot {index+1} vazio."); return; }

        CartaDados c = mao_player[index];
        if (c.custo > mana_player)
        { Debug.Log($"[CARTA] Mana insuficiente! '{c.nome}' custa {c.custo}, você tem {mana_player}."); return; }

        AnimarCarta();
        FecharPreVisualizacao();

        mana_player -= c.custo;
        mao_player.RemoveAt(index);
        lixo_player.Add(c);
        cartaSelecionada = Mathf.Clamp(index, 0, Mathf.Max(0, mao_player.Count - 1));

        ResolverCarta(c,
            marcadores_inimigo, ref vida_atual_inimigo, ref escudo_inimigo,
            marcadores_player,  ref vida_atual_guaxo,  ref escudo_player,
            "PLAYER");

        if (ChecarFimDeBatalha()) return;

        Debug.Log($"[MANA] Restante: {mana_player}/{manaMax_player}");
        AtualizarMaoVisual();
        ImprimirMao();
    }

    void PassarTurno()
    {
        Debug.Log("[TURNO] Passando para o inimigo...");
        estadoatual = EstadoDaBatalha.TURNO_INIMIGO;
        Invoke(nameof(TurnoIA), 1f);
    }

    void AtacarComEspada()
    {
        if (anim_guaxo != null)
            anim_guaxo.Play("atacar", 0, 0f);

        int dano = 2;
        int absorvido = Mathf.Min(escudo_inimigo, dano);
        escudo_inimigo = Mathf.Max(0, escudo_inimigo - absorvido);
        int danoReal = dano - absorvido;
        vida_atual_inimigo -= danoReal;
        vida_atual_guaxo -= 1;

        Debug.Log($"[ESPADA] Guaxo causou {danoReal} de dano ({absorvido} absorvido) e perdeu 1 de vida.");
        if (!ChecarFimDeBatalha())
            AtualizarEspada();
    }

    void AnimarCarta()
    {
        if (anim_guaxo == null) return;

        anim_guaxo.Play("carta", 0, 0f);
    }

    // ══════════════════════════════════════════════════════════════════════
    //  TURNO DA IA
    // ══════════════════════════════════════════════════════════════════════
    void TurnoIA()
    {
        manaMax_ia = Mathf.Min(10, turno);
        mana_ia    = manaMax_ia;

        TickQueimando(marcadores_player, ref vida_atual_guaxo, "player");
        if (ChecarFimDeBatalha()) return;

        Comprar(mao_ia, deck_ia, lixo_ia, 1);
        Debug.Log($"\n[IA] ======= TURNO DA IA — mana: {mana_ia}/{manaMax_ia} =======");

        bool jogou = true;
        bool usouCarta = false;
        while (jogou)
        {
            jogou = false;
            CartaDados melhor = null;
            int melhorValor = -1;

            foreach (var c in mao_ia)
            {
                if (c.custo > mana_ia) continue;
                int v = ValorCarta(c, marcadores_player);
                if (v > melhorValor) { melhorValor = v; melhor = c; }
            }

            if (melhor != null)
            {
                mana_ia -= melhor.custo;
                mao_ia.Remove(melhor);
                lixo_ia.Add(melhor);
                ResolverCarta(melhor,
                    marcadores_player,  ref vida_atual_guaxo,  ref escudo_player,
                    marcadores_inimigo, ref vida_atual_inimigo, ref escudo_inimigo,
                    "IA");
                if (ChecarFimDeBatalha()) return;
                usouCarta = true;
                jogou = true;
            }
        }

        if (!usouCarta)
            Debug.Log("[IA] Nenhuma carta jogável; passando o turno.");

        estadoatual = EstadoDaBatalha.TURNO_PLAYER;
        IniciarTurnoPlayer();
    }

    int ValorCarta(CartaDados c, Dictionary<Marcador,int> marcadoresAlvo)
    {
        int v = c.dano + c.cura + c.escudo;
        if (c.consumeMarcador != Marcador.Nenhum
            && marcadoresAlvo.TryGetValue(c.consumeMarcador, out int stacks) && stacks > 0)
            v += c.bonusDano + c.bonusCura;
        return v;
    }

    // ══════════════════════════════════════════════════════════════════════
    //  RESOLVER CARTA
    // ══════════════════════════════════════════════════════════════════════
    void ResolverCarta(CartaDados carta,
                       Dictionary<Marcador,int> marcadoresAlvo, ref int vidaAlvo,   ref int escudoAlvo,
                       Dictionary<Marcador,int> marcadoresCaster, ref int vidaCaster, ref int escudoCaster,
                       string quem)
    {
        int danoFinal = carta.dano;
        int curaFinal = carta.cura;
        string bonus  = "";

        // consome marcador bônus
        if (carta.consumeMarcador != Marcador.Nenhum
            && marcadoresAlvo.TryGetValue(carta.consumeMarcador, out int stacks) && stacks > 0)
        {
            marcadoresAlvo[carta.consumeMarcador]--;
            danoFinal += carta.bonusDano;
            curaFinal += carta.bonusCura;
            bonus = $" ★ COMBO! consumiu '{carta.consumeMarcador}' (+{carta.bonusDano} dano / +{carta.bonusCura} cura)";
        }

        // aplica marcador no alvo
        if (carta.aplicaMarcador != Marcador.Nenhum
            && marcadoresAlvo.ContainsKey(carta.aplicaMarcador))
        {
            marcadoresAlvo[carta.aplicaMarcador] += carta.qtdMarcador;
            Debug.Log($"[MARCADOR] {carta.aplicaMarcador} no alvo: {marcadoresAlvo[carta.aplicaMarcador]}");
        }

        // escudo no caster
        if (carta.escudo > 0)
        {
            escudoCaster += carta.escudo;
            Debug.Log($"[ESCUDO] {quem} ganha {carta.escudo}. Total: {escudoCaster}");
        }

        // dano ao alvo (absorve escudo do alvo)
        if (danoFinal > 0)
        {
            int absorvido = Mathf.Min(escudoAlvo, danoFinal);
            escudoAlvo    = Mathf.Max(0, escudoAlvo - absorvido);
            int danoReal  = danoFinal - absorvido;
            vidaAlvo     -= danoReal;
            Debug.Log($"[DANO] {quem} causou {danoReal} ({absorvido} absorvido). Alvo HP: {vidaAlvo}");
        }

        // cura ao caster
        if (curaFinal > 0)
        {
            vidaCaster = Mathf.Min(vida_guaxo, vidaCaster + curaFinal);
            Debug.Log($"[CURA] {quem} curou {curaFinal}. HP: {vidaCaster}");
        }

        Debug.Log($"[{quem}] '{carta.nome}' ({carta.classe}) custo:{carta.custo}{bonus}");
        Debug.Log($"    PlayerHP:{vida_atual_guaxo} EscP:{escudo_player} | InimigoHP:{vida_atual_inimigo} EscI:{escudo_inimigo}");
        ImprimirMarcadores();
    }

    // ══════════════════════════════════════════════════════════════════════
    //  UTILIDADES
    // ══════════════════════════════════════════════════════════════════════
    void TickQueimando(Dictionary<Marcador,int> marcadores, ref int vida, string alvo)
    {
        if (marcadores[Marcador.Bolha] <= 0) return;
        int tick = marcadores[Marcador.Bolha];
        vida -= tick;
        marcadores[Marcador.Bolha] = Mathf.Max(0, marcadores[Marcador.Bolha] - 1);
        Debug.Log($"[BOLHA] {alvo} sofre {tick}. Cargas restantes: {marcadores[Marcador.Bolha]}");
    }

    void Comprar(List<CartaDados> mao, List<CartaDados> deck, List<CartaDados> lixo, int n)
    {
        for (int i = 0; i < n; i++)
        {
            if (deck.Count == 0)
            {
                if (lixo.Count == 0) return;
                deck.AddRange(lixo); lixo.Clear(); Embaralhar(deck);
                Debug.Log("[DECK] Descarte embaralhado de volta.");
            }
            if (mao.Count >= 8) { deck.RemoveAt(0); Debug.Log("[MAO] Cheia — carta queimada."); continue; }
            mao.Add(deck[0]); deck.RemoveAt(0);
        }
    }

    void Embaralhar(List<CartaDados> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
    }

    bool ChecarFimDeBatalha()
    {
        if (vida_atual_inimigo <= 0) { estadoatual = EstadoDaBatalha.VITORIA; Vitoria(); return true; }
        if (vida_atual_guaxo   <= 0) { estadoatual = EstadoDaBatalha.DERROTA;  Derrota();  return true; }
        return false;
    }

    void ImprimirMao()
    {
        if (mao_player.Count == 0) { Debug.Log("[MAO] Sem cartas na mão."); return; }
        var sb = new System.Text.StringBuilder("[MAO DO PLAYER]\n");
        for (int i = 0; i < mao_player.Count && i < 4; i++)
        {
            var c = mao_player[i];
            sb.AppendLine($"  [{i+1}] {c.nome} ({c.classe}) custo:{c.custo}");
        }
        sb.Append($"  [Setas] Selecionar | [Cima/Enter] Jogar | [E] Passar turno");
        Debug.Log(sb.ToString());
    }

    void AtualizarMaoVisual()
    {
        if (slotsMaoPlayer == null) return;

        cartaSelecionada = Mathf.Clamp(cartaSelecionada, 0, Mathf.Max(0, mao_player.Count - 1));
        if (layoutMaoPlayer == null && slotsMaoPlayer.Length > 0 && slotsMaoPlayer[0] != null)
            layoutMaoPlayer = slotsMaoPlayer[0].transform.parent.GetComponent<CardHandLayout>();
        if (layoutMaoPlayer != null)
            layoutMaoPlayer.selectedIndex = cartaSelecionada;

        for (int i = 0; i < slotsMaoPlayer.Length; i++)
        {
            Image slot = slotsMaoPlayer[i];
            if (slot == null) continue;

            bool temCarta = i < mao_player.Count && mao_player[i] != null;
            slot.enabled = temCarta && mao_player[i].imagem != null;

            if (temCarta)
                slot.sprite = mao_player[i].imagem;
        }
    }

    void SelecionarCarta(int index)
    {
        if (mao_player.Count == 0) return;

        cartaSelecionada = Mathf.Clamp(index, 0, mao_player.Count - 1);
        if (layoutMaoPlayer != null)
            layoutMaoPlayer.selectedIndex = cartaSelecionada;
    }

    void AbrirPreVisualizacao()
    {
        if (mao_player.Count == 0 || cartaSelecionada >= mao_player.Count) return;

        CartaDados carta = mao_player[cartaSelecionada];
        if (carta == null) return;

        if (cardPreview == null && slotsMaoPlayer != null && slotsMaoPlayer.Length > 0)
        {
            cardPreview = slotsMaoPlayer[0].GetComponentInParent<CardPreviewController>();
            if (cardPreview == null)
                cardPreview = gameObject.AddComponent<CardPreviewController>();

            Canvas handCanvas = slotsMaoPlayer[0].GetComponentInParent<Canvas>();
            cardPreview.canvasRoot = handCanvas != null ? handCanvas.rootCanvas : null;
        }

        if (cardPreview == null)
        {
            Debug.LogError("[PREVIA] CardPreviewController não foi configurado.");
            return;
        }

        cardPreview.Show(carta.imagem);
        cartaEmPreVisualizacao = cardPreview.IsVisible();
    }

    void FecharPreVisualizacao()
    {
        if (!cartaEmPreVisualizacao) return;

        if (cardPreview != null)
            cardPreview.Hide();
        cartaEmPreVisualizacao = false;
    }

    void ImprimirMarcadores()
    {
        Debug.Log($"[MARCADORES] Player  — Semente:{marcadores_player[Marcador.Semente]} Mel:{marcadores_player[Marcador.Mel]} Bolha:{marcadores_player[Marcador.Bolha]}");
        Debug.Log($"[MARCADORES] Inimigo — Semente:{marcadores_inimigo[Marcador.Semente]} Mel:{marcadores_inimigo[Marcador.Mel]} Bolha:{marcadores_inimigo[Marcador.Bolha]}");
    }

    public void AtualizarEspada()
    {
        if (vida_guaxo <= 0 || fotos_da_espada == null || fotos_da_espada.Length == 0) return;
        int decimo = Mathf.Max(1, vida_guaxo / 10);
        int indice = Mathf.Clamp(vida_atual_guaxo / decimo, 0, 10);
        if (indice < fotos_da_espada.Length) espada.sprite = fotos_da_espada[indice];
    }

    public void Derrota() { Debug.Log("[FIM] DERROTA!"); Invoke(nameof(Sair), 2f); }
    public void Vitoria() { Debug.Log("[FIM] VITÓRIA!"); Invoke(nameof(Sair), 2f); }
    public void Sair()    { SceneManager.LoadScene("mapa"); }
}
