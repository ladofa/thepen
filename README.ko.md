[English](README.md) | **한국어**

# ThePen
ThePen은 Windows 화면 위에 필기하는 프로그램입니다. 제 온라인 강의에 쓰려고 만들기 시작했습니다. 무료이며, 널리 쓰이고 도움이 되기를 바랍니다.

![도장과 도형](store/screenshots/1-stamps-and-shapes.png)

## 내려받기
ThePen은 Microsoft Store에 있습니다. 무료입니다.

<a href="https://apps.microsoft.com/detail/9P2S4QXB0ZFX">
  <img src="https://get.microsoft.com/images/ko%20dark.svg" width="200" alt="Microsoft Store에서 다운로드">
</a>

 * 스토어 페이지 : https://apps.microsoft.com/detail/9P2S4QXB0ZFX
 * 또는 Microsoft Store 앱에서 "ThePen"을 검색하세요.
 * 스토어판은 Microsoft가 서명하므로 SmartScreen이나 스마트 앱 컨트롤 경고가 없고, 자동으로 업데이트됩니다.

<details>
<summary>이전 zip 버전 (Alpha12)</summary>

 * https://github.com/ladofa/thepen/releases/download/%23thepenalpha/ThePen-alpha12.zip
 * zip 버전은 서명되어 있지 않습니다. Windows SmartScreen 경고가 뜰 수 있고, 추가 정보를 눌러 실행해야 합니다. 스마트 앱 컨트롤이 켜져 있으면 아예 차단될 수 있습니다.

<img src="images/w1.jpg" width="40%" height="40%">
<img src="images/w2.jpg" width="40%" height="40%">
<img src="images/w3.jpg" width="40%" height="40%">
</details>

## 스크린샷
| 격자 | 설정 |
|---|---|
| ![격자](store/screenshots/2-grid.png) | ![설정](store/screenshots/3-settings.png) |

## 주요 기능
 * 한 키 단축키 : 키보드 키 하나만 눌러 펜 종류와 색을 바꿉니다.

 ![한 키 단축키](images/onekey.jpg)
 * 쉬운 전환 : 스타일러스 펜을 들기만 하면 필기 모드로 바뀌고, 마우스를 움직이면 필기 모드에서 빠져나옵니다.
   - 일부 프로그램(Chrome, Edge, VSCode 등) 위에서는 동작하지 않습니다. 이럴 때는 펜을 모니터 가장자리로 옮기면 모드가 바뀝니다. 마우스 포인터를 모자 아이콘에 올려도 됩니다.

   ![가장자리 영역](images/edgearea.jpg)
 * 마우스를 흔들어 필기 전체 지우기.
 * 도형 : 직선, 원, 사각형, 격자 (한 키 단축키를 누르고 있거나, 도구 모음에서 고릅니다)
 * 도장 : 키를 누르기만 하면 도장이 찍힙니다. 도구 모음에서 골라도 됩니다.
 * 화살표 : 자유 곡선이나 도형 끝에 화살표를 붙입니다.
 * 오버레이 - HTML 페이지를 화면 위에 띄웁니다. (시계, 카운트다운, 문구, 칠판 등) (단축키 : 오버레이1~4에 Shift+F5 ~ Shift+F8)
   - 설정 맨 아래에서 오버레이1~4마다 `.html` 파일을 찾아보기로 고르거나, "HTML 끌어다 놓기" 칸에 파일을 끌어다 놓습니다.
   - 오버레이는 필기 중에도 계속 보입니다. 클릭은 일반 모드에서만 되고, 필기 모드에서는 그 위에도 필기가 됩니다.
   - 페이지 배경은 투명하게 둡니다. 꾸민 요소만 보이고, 나머지 화면은 그대로 클릭할 수 있습니다.
   - "AI 프롬프트 복사"를 누르면 ThePen 오버레이 규칙을 설명한 프롬프트가 복사됩니다. AI(Claude, Gemini, ChatGPT 등)에 붙여 넣고 맨 아래에 원하는 기능을 적은 뒤, 받은 코드를 `.html` 파일로 저장하세요.
   - JavaScript가 브라우저와 똑같이 동작합니다. 오버레이를 켤 때마다 파일을 다시 읽으므로, 고친 뒤 다시 켜면 됩니다.
   - 판 오버레이 : `<head>`에 `<meta name="thepen-layer" content="background">`가 있는 페이지는 필기 아래에 그려집니다. 그래서 가상 칠판처럼 화면 전체를 덮을 수 있습니다.
   - 예제 : [overlay-samples](overlay-samples) (`clock.html`, `countdown.html`, `message.html`, `chalkboard.html`)
     - 프로그램과 함께 설치되며(`Overlays` 폴더), 오버레이1~4의 기본값입니다 : 1 시계, 2 카운트다운, 3 문구, 4 칠판.
     - 고치려면 같은 이름으로 `문서\ThePen\Overlays\`에 복사한 뒤 복사본을 고치세요. 설치된 파일 대신 복사본을 씁니다.
     - `message.html`은 화면 위나 아래(가운데 또는 왼쪽)에 문구를 띄웁니다. 일반 모드에서 문구를 클릭하면 내용과 위치를 고칠 수 있고, 자주 쓰는 문구를 목록에 저장해 두었다가 다시 고를 수 있습니다.
   - Microsoft Edge WebView2 런타임이 필요합니다. Windows 11과 최근 Windows 10에는 기본으로 들어 있습니다.
   - `.html` 파일을 지정하지 않으면 기존 오버레이 스크립트(`overlay1.txt`, ...)를 씁니다.
 * 배경과 오버레이 스크립트 파일(`back1.png`, `overlay1.txt`, ...)은 `문서\ThePen` 폴더 또는 프로그램 폴더에서 읽습니다.
 * 설정은 `%APPDATA%\ThePen\settings.json`(읽을 수 있는 JSON 파일)에 저장됩니다. 이 파일을 복사해 두면 백업이 되고, 다른 PC로 옮길 수도 있습니다. (1.1 이전 버전은 레지스트리에 저장했고, 그 설정은 처음 한 번 옮겨 옵니다.)
 * 우클릭한 채 움직여 지우기.
 * 색 팔레트 교체 (단축키 : 숫자 키 7(&))
 * 다중 보드 (단축키 : Shift+F1, Shift+F2, Shift+F3)
 * 21개 언어 지원, Windows 표시 언어를 따릅니다 : English, 한국어, 日本語, 简体中文, 繁體中文, Español, Français, Deutsch, Italiano, Português, Русский, Українська, Polski, Nederlands, Svenska, Türkçe, العربية, हिन्दी, Bahasa Indonesia, Tiếng Việt, ไทย. AI 프롬프트도 같은 언어로 복사됩니다.
   - 번역은 [ThePen/Lang](ThePen/Lang)(`ko.json` 등)과 [ThePen/Prompts](ThePen/Prompts)에 있습니다. 고칠 점이 있으면 알려 주세요.

## 참고한 프로그램
 * Epic Pen : https://epic-pen.com/
 * 판서펜 : https://kinfolksoft.com/%EB%B8%8C%EB%A6%AC%ED%95%91%ED%8E%9Cbriefing-pen-2/

## 도움받은 글
기법을 익히는 데 도움이 된 글입니다. 이 글들의 코드는 이 프로젝트에 들어 있지 않습니다.
 * 저수준 마우스 훅 : https://poorman.tistory.com/297
 * WPF 전역 단축키 : https://social.technet.microsoft.com/wiki/contents/articles/30568.wpf-implementing-global-hot-keys.aspx
 * 제목 표시줄 없는 창 옮기기 : https://gigong.tistory.com/99
 * InkCanvas 실행 취소/다시 실행 : https://stackoverflow.com/questions/6368517
 * 마우스 이벤트 발생시키기 : https://stackoverflow.com/questions/2421304

## 개발 환경
 * WPF C#, .NET 10
 * PixiEditor.ColorPicker (3.4.1) - MIT 라이선스

## 릴리스 노트
[영문 README의 Release Notes](README.md#release-notes)를 참고하세요.

## 라이선스
Copyright (c) 2021-2026 ladofa

ThePen은 무료이며 앞으로도 무료입니다. [PolyForm Noncommercial License 1.0.0](LICENSE.md)을 따릅니다.
 * 비상업적 목적이라면 자유롭게 사용, 수정, 재배포할 수 있습니다.
 * 재배포할 때에는 라이선스와 [NOTICE](NOTICE)의 `Required Notice` 줄을 함께 전달해야 합니다.
 * 추가 허용 : ThePen을 실행하고 사용하는 것은 직장, 유료 강의, 그 밖의 상업 활동을 포함해 어떤 목적으로든 허용됩니다.
 * ThePen을 판매하거나, 사본에 요금을 받거나, 유료로 판매·제공되는 제품이나 서비스에 포함할 수 없습니다.

위 설명은 요약이며, 법적 효력은 영문 라이선스 원문에 있습니다. 제3자 구성 요소와 라이선스는 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)에 있습니다.
