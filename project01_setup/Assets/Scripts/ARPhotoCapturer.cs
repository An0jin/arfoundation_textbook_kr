using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace ARTextbook.Project01
{
    /// <summary>
    /// 현재 화면 캡처, 비동기 PNG 파일 저장 및 캡처 텍스처 메모리 해제를 담당한다.
    /// </summary>
    public class ARPhotoCapturer : MonoBehaviour
    {
        public Texture2D LastPhoto { get; private set; }
        public string LastFileName { get; private set; }

        private void OnDestroy()
        {
            // Texture2D는 C# GC가 자동 해제하지 않으므로 오브젝트 파괴 시 직접 해제한다.
            if (LastPhoto != null)
            {
                Destroy(LastPhoto);
            }
        }

        /// <summary>
        /// 프레임 끝에서 화면을 캡처하고, 디스크 쓰기는 비동기로 처리해 UI 끊김을 줄인다.
        /// </summary>
        public IEnumerator CaptureAndSave()
        {
            yield return new WaitForEndOfFrame();

            Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();

            // EncodeToPNG는 Unity 메인 스레드 전용 API다.
            byte[] pngBytes = photo.EncodeToPNG();

            string folderPath = Path.Combine(Application.persistentDataPath, "Captures");
            Directory.CreateDirectory(folderPath);

            // 밀리초(fff)를 포함해 1초 내 연속 촬영 시 파일명 충돌을 방지한다.
            string fileName = "AR_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            string filePath = Path.Combine(folderPath, fileName);

            // 디스크 쓰기는 비동기(File.WriteAllBytesAsync)로 실행해 메인 스레드 블로킹을 피한다.
            Task writeTask = File.WriteAllBytesAsync(filePath, pngBytes);
            while (!writeTask.IsCompleted)
            {
                yield return null;
            }

            if (LastPhoto != null)
            {
                Destroy(LastPhoto);
            }

            LastPhoto = photo;
            LastFileName = fileName;
        }
    }
}
