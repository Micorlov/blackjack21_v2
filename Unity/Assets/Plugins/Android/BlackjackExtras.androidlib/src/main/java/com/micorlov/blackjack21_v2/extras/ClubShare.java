package com.micorlov.blackjack21_v2.extras;

import android.app.Activity;
import android.content.ClipData;
import android.content.Intent;
import android.graphics.*;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import androidx.annotation.Keep;
import androidx.core.content.FileProvider;
import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;

@Keep
public final class ClubShare extends FileProvider {
    private static void line(Canvas canvas, String label, int x, int y, int max, int size, int color) {
        Paint paint = new Paint(Paint.ANTI_ALIAS_FLAG);
        paint.setTypeface(Typeface.DEFAULT_BOLD);
        paint.setColor(color);
        paint.setTextSize(size);
        float width = paint.measureText(label);
        if (width > max) paint.setTextSize(size * max / width);
        canvas.drawText(label, x, y, paint);
    }

    // Draw only game results. Never include the account, wallet or another app's UI.
    public static boolean open(Activity host, String text, String title, String score, String detail) throws IOException {
        if (host == null || host.isFinishing()) return false;
        File folder = new File(host.getCacheDir(), "club-scorecards");
        if (!folder.isDirectory() && !folder.mkdirs()) return false;
        File[] prior = folder.listFiles();
        if (prior != null) for (File file : prior)
            if (file.lastModified() < System.currentTimeMillis() - 86400000L) file.delete();
        File image = File.createTempFile("blackjack-", ".png", folder);
        Bitmap bitmap = Bitmap.createBitmap(1200, 720, Bitmap.Config.ARGB_8888);
        try (FileOutputStream out = new FileOutputStream(image)) {
            Canvas canvas = new Canvas(bitmap);
            canvas.drawColor(0xff091625);
            Paint paint = new Paint(Paint.ANTI_ALIAS_FLAG);
            paint.setColor(0xff0e3b2e);
            canvas.drawRoundRect(36, 36, 1164, 684, 36, 36, paint);
            paint.setColor(0xffffd167);
            paint.setStyle(Paint.Style.STROKE);
            paint.setStrokeWidth(4);
            canvas.drawRoundRect(36, 36, 1164, 684, 36, 36, paint);
            Drawable icon = host.getApplicationInfo().loadIcon(host.getPackageManager());
            icon.setBounds(84, 86, 196, 198);
            icon.draw(canvas);
            line(canvas, "BLACKJACK 21", 224, 161, 850, 56, 0xffffd167);
            line(canvas, title, 84, 306, 1020, 52, Color.WHITE);
            line(canvas, score, 84, 476, 690, 124, 0xff9fe6c9);
            line(canvas, detail, 84, 590, 690, 45, Color.WHITE);
            Bitmap qr = BitmapFactory.decodeResource(host.getResources(), R.drawable.club_invite);
            canvas.drawBitmap(qr, null, new Rect(828, 362, 1098, 632), new Paint());
            qr.recycle();
            if (!bitmap.compress(Bitmap.CompressFormat.PNG, 100, out)) return false;
        } finally { bitmap.recycle(); }
        Uri uri = getUriForFile(host, host.getPackageName() + ".clubshare", image);
        Intent share = new Intent(Intent.ACTION_SEND).setType("image/png")
            .putExtra(Intent.EXTRA_STREAM, uri).putExtra(Intent.EXTRA_TEXT, text)
            .addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        share.setClipData(ClipData.newUri(host.getContentResolver(), "Blackjack 21", uri));
        host.startActivity(Intent.createChooser(share, null));
        return true;
    }
}
