#!/bin/zsh
# Runs the EditMode tests, then exports the Xcode project of an iPhone preview. It has its own bundle id, so it installs
# beside the released game and leaves that game's save alone. Heavy: run it by hand when no other Unity job is running.
set -e
cd "${0:A:h}/../.."
OUT=$PWD/Unity/Builds/ios-preview; mkdir -p $OUT; rm -f $OUT/edit.xml
UNITY=/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity
room() {
  local free=$(df -g /System/Volumes/Data | awk 'END{print $4}')
  echo "[$(date +%H:%M)] $1 (disk free: ${free} GB)"
  (( free >= 10 )) || { echo "STOPPED: under 10 GB of disk free"; exit 1; }
}

room "1/2 rules tests"
$UNITY -batchmode -nographics -projectPath Unity -buildTarget iOS -runTests -testPlatform EditMode \
  -testResults $OUT/edit.xml -logFile $OUT/edit.log || echo "Some tests failed or did not run; see $OUT/edit.log"

room "2/2 export for the iPhone"
IOS_BUNDLE_ID=com.micorlov.blackjack21-v2.preview IOS_BUILD_NUMBER=30 IOS_ORIENTATION=portrait \
IOS_ICON=Assets/IosIcon/icon-1024.png IOS_PRE=Blackjack.EditorTools.BuildTools.Configure IOS_OUT=$OUT/xcode \
$UNITY -batchmode -nographics -quit -projectPath Unity -buildTarget iOS -executeMethod IosStoreBuild.Build \
  -logFile $OUT/export.log || { echo "STOPPED: the export failed, see $OUT/export.log"; exit 1; }
echo "DONE: the Xcode project is ready in $OUT/xcode"
