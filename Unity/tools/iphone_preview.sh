#!/bin/zsh
# iphone_preview.sh         exports the Xcode project of an iPhone preview. It has its own bundle id, so it installs beside
#                           the released game and leaves that game's save alone.
# iphone_preview.sh android builds the debug-signed Android APK with Google's sample ads.
# iphone_preview.sh tests   runs the EditMode tests instead.
# iphone_preview.sh visual [name]  draws every screen to Unity/Builds/ios-preview/shots and runs the design-rules audit
#                           (or only the PlayMode tests that match the name).
# Heavy: run it when no other Unity job is running.
set -e
cd "${0:A:h}/../.."
OUT=$PWD/Unity/Builds/ios-preview; mkdir -p $OUT
UNITY=/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity
free=$(df -g /System/Volumes/Data | awk 'END{print $4}')
echo "[$(date +%H:%M)] ${1:-export} (disk free: ${free} GB)"
(( free >= 10 )) || { echo "STOPPED: under 10 GB of disk free"; exit 1; }

if [[ $1 == tests ]]; then
  rm -f $OUT/edit.xml
  exec $UNITY -batchmode -nographics -projectPath Unity -buildTarget Android -runTests -testPlatform EditMode \
    -testResults $OUT/edit.xml -logFile $OUT/edit.log
fi
if [[ $1 == visual ]]; then
  rm -rf $OUT/shots $OUT/play.xml; mkdir -p $OUT/shots
  BJ_SHOTS=$OUT/shots exec $UNITY -batchmode -projectPath Unity -buildTarget Android -runTests -testPlatform PlayMode ${2:+-testFilter $2} \
    -testResults $OUT/play.xml -logFile $OUT/play.log
fi
if [[ $1 == android ]]; then
  exec $UNITY -batchmode -nographics -quit -projectPath Unity -buildTarget Android \
    -executeMethod Blackjack.EditorTools.BuildTools.BuildAndroid -logFile $OUT/android.log
fi
IOS_BUNDLE_ID=com.micorlov.blackjack21-v2.preview IOS_BUILD_NUMBER=30 IOS_ORIENTATION=portrait \
IOS_ICON=Assets/IosIcon/icon-1024.png IOS_PRE=Blackjack.EditorTools.BuildTools.Configure IOS_OUT=$OUT/xcode \
exec $UNITY -batchmode -nographics -quit -projectPath Unity -buildTarget iOS -executeMethod IosStoreBuild.Build \
  -logFile $OUT/export.log
