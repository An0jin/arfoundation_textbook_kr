using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace ARTextbook.Project01
{
    /// <summary>
    /// 현재 화면 캡처, PNG 파일 저장 및 캡처 텍스처 메모리 해제를 담당한다.
    /// </summary>
    public class ARPhotoCapturer : MonoBehaviour
    {
        // 가장 최근에 촬영한 텍스처 (UI 미리보기에서 읽기 전용으로 참조)
        public Texture2D LastPhoto { get; private set; }

        // 가장 최근에 저장된 파일 이름 (UI 상태 표시용)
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
        /// 현재 프레임 렌더링이 끝난 시점에 화면을 캡처해 앱 전용 저장소에 PNG로 저장한다.
        /// </summary>
        public IEnumerator CaptureAndSave()
        {
            // 모든 카메라와 렌더링이 완료되는 프레임 끝까지 대기해야 빈 화면이 찍히지 않는다.
            yield return new WaitForEndOfFrame();

            // 현재 화면 버퍼를 Texture2D로 캡처한다.
            Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();

            // Android 13+ 권한 충돌이 없는 앱 전용 경로(persistentDataPath) 아래 Captures 폴더 생성
            string folderPath = Path.Combine(Application.persistentDataPath, "Captures");
            Directory.CreateDirectory(folderPath);

            // 현재 시각 기반의 고유 파일명으로 PNG 바이트 인코딩 후 디스크에 저장
            string fileName = "AR_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            string filePath = Path.Combine(folderPath, fileName);
            File.WriteAllBytes(filePath, photo.EncodeToPNG());

            // 직전 캡처 텍스처가 남아 있다면 메모리 누수 방지를 위해 먼저 해제한다.
            if (LastPhoto != null)
            {
                Destroy(LastPhoto);
            }

            LastPhoto = photo;
            LastFileName = fileName;
        }
    }
}
