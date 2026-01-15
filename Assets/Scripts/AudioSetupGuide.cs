using UnityEngine;

public class AudioSetupGuide : MonoBehaviour
{
    [Header("GUIA DE CONFIGURAÇÃO DO SISTEMA DE ÁUDIO")]
    [Header("")]
    [Header("1. Crie um GameObject vazio chamado 'AudioManager'")]
    [Header("2. Adicione o componente 'AudioManager' a ele")]
    [Header("3. Arraste os AudioClips para os campos:")]
    [Header("   - Move Sound: Som de movimento (ex: Minimalist1.wav)")]
    [Header("   - Capture Sound: Som de captura (ex: Minimalist3.wav)")]
    [Header("   - Select Sound: Som de seleção (ex: Minimalist2.wav)")]
    [Header("")]
    [Header("AudioClips sugeridos da pasta UI Soundpack/WAV:")]
    [Header("   Move: Minimalist1, Minimalist2, Modern1, Wood Block1")]
    [Header("   Capture: Modern3, Modern4, Retro3")]
    [Header("   Select: Coffee1, Abstract1, Minimalist4")]
    [Header("")]
    [Header("CONTROLES NO MENU:")]
    [Header("   - Menu Principal: Toggle Áudio Liga/Desliga")]
    [Header("   - Menu de Pausa: Toggle Áudio Liga/Desliga")]
    [Header("")]
    [Header("AS INSTRUÇÕES DA CÂMERA:")]
    [Header("   - Foram removidas do HUD do jogo")]
    [Header("   - Agora aparecem apenas no Menu Principal")]

    [Header("")]
    [Header("Sons Recomendados (arraste aqui):")]
    public AudioClip recommendedMoveSound;
    public AudioClip recommendedCaptureSound;
    public AudioClip recommendedSelectSound;
}
