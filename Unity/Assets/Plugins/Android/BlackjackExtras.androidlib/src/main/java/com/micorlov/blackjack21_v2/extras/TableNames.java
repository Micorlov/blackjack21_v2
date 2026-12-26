package com.micorlov.blackjack21_v2.extras;

import android.app.Activity;
import android.media.AudioFormat;
import android.os.Bundle;
import android.speech.tts.TextToSpeech;
import android.speech.tts.UtteranceProgressListener;
import android.speech.tts.Voice;
import androidx.annotation.Keep;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.util.HashMap;
import java.util.Locale;
import java.util.Map;

/** Render first names ahead of play. Never speak over Unity or wait for the engine on a turn. */
@Keep
public final class TableNames extends UtteranceProgressListener {
    private final Map<String, float[]> ready = new HashMap<>();
    private final Map<String, File> pending = new HashMap<>();
    private final File cache;
    private TextToSpeech engine;
    private boolean initialized;
    private final ByteArrayOutputStream audio = new ByteArrayOutputStream();
    private int rate;

    public TableNames(Activity activity) {
        cache = activity.getCacheDir();
        activity.runOnUiThread(() -> {
            synchronized (this) {
                engine = new TextToSpeech(activity.getApplicationContext(), this::init);
            }
        });
    }

    private synchronized void init(int status) {
        if (engine == null || status != TextToSpeech.SUCCESS) return;
        engine.setOnUtteranceProgressListener(this);
        initialized = true;
        for (String name : pending.keySet().toArray(new String[0])) render(name);
    }

    public synchronized void prepare(String name) {
        if (pending.containsKey(name) || ready.containsKey(name) || pending.size() >= 12) return;
        pending.put(name, null);
        if (initialized) render(name);
    }

    private void render(String name) {
        try {
            String language;
            switch (Character.UnicodeScript.of(name.codePointAt(0))) {
                case HEBREW: language = "he"; break;
                case ARABIC: language = "ar"; break;
                case CYRILLIC: language = "ru"; break;
                case HAN: language = "zh"; break;
                case HIRAGANA: case KATAKANA: language = "ja"; break;
                default: language = "en";
            }
            Voice best = null;
            for (Voice voice : engine.getVoices()) {
                if (voice.isNetworkConnectionRequired() ||
                        voice.getFeatures().contains(TextToSpeech.Engine.KEY_FEATURE_NOT_INSTALLED) ||
                        !voice.getLocale().getLanguage().equals(new Locale(language).getLanguage())) continue;
                if (best == null || voice.getQuality() > best.getQuality()) best = voice;
            }
            if (best != null && engine.setVoice(best) == TextToSpeech.SUCCESS) {
                File file = File.createTempFile("bj-", ".wav", cache);
                pending.put(name, file);
                if (engine.synthesizeToFile(name, new Bundle(), file, name) == TextToSpeech.SUCCESS) return;
            }
        } catch (IOException | RuntimeException ignored) { }
        onError(name);
    }

    @Override public void onStart(String id) { }
    @Override public synchronized void onBeginSynthesis(String id, int hz, int format, int channels) {
        audio.reset();
        rate = channels == 1 && format == AudioFormat.ENCODING_PCM_16BIT ? hz : 0;
    }

    @Override public synchronized void onAudioAvailable(String id, byte[] bytes) {
        if (rate > 0 && audio.size() < rate * 4) audio.write(bytes, 0, bytes.length);
    }

    @Override public synchronized void onDone(String id) {
        if (rate > 0 && pending.containsKey(id)) {
            float[] samples = convert(audio.toByteArray(), rate);
            if (ready.size() >= 24) ready.clear();
            if (samples != null) ready.put(id, samples);
        }
        onError(id);
    }

    @Override public synchronized void onError(String id) {
        File file = pending.remove(id);
        if (file != null) file.delete();
        rate = 0;
    }

    // Match Maya's mono 32 kHz clips and 20 ms animation boundaries.
    static float[] convert(byte[] bytes, int hz) {
        short[] pcm = new short[bytes.length / 2];
        ByteBuffer.wrap(bytes).order(ByteOrder.LITTLE_ENDIAN).asShortBuffer().get(pcm);
        int start = 0, end = pcm.length, peak = 0;
        while (start < end && Math.abs(pcm[start]) < 100) ++start;
        while (end > start && Math.abs(pcm[end - 1]) < 100) --end;
        if (end - start < hz / 12 || end - start > hz * 1.6) return null;
        for (int i = start; i < end; ++i) peak = Math.max(peak, Math.abs(pcm[i]));
        int size = (int)((end - start - 1) * 32000L / hz);
        float[] samples = new float[((size + 639) / 640 + 6) * 640];
        for (int i = 0; i < size; ++i) {
            double pos = start + i * (double)hz / 32000;
            int j = (int)pos;
            samples[i + 640] = (float)(pcm[j] + (pcm[j+1] - pcm[j]) * (pos - j)) * .6f / peak;
        }
        return samples;
    }

    public synchronized float[] get(String name) { return ready.get(name); }

    public synchronized void close() {
        if (engine != null) engine.shutdown();
        engine = null;
        for (File file : pending.values()) if (file != null) file.delete();
        pending.clear();
        ready.clear();
    }
}
