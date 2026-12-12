import org.junit.jupiter.api.Disabled;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.Timeout;

import java.util.concurrent.TimeUnit;

import static org.junit.jupiter.api.Assertions.*;

class WordsTest {

    @org.junit.jupiter.api.BeforeAll
    static void setUp() {
        System.out.println("До начала теста методов");
    }

    @org.junit.jupiter.api.AfterAll
    static void tearDown() {
        System.out.println("После теста методов");
    }

    @org.junit.jupiter.api.Test
    void wordWithLetter() {
        Words words = new Words();
        String expected = "хитрить", actual;
        actual = words.WordWithLetter("Я вам прямо скажу, — сказал князь Василий тоном хитрого человека," +
                " убедившегося в ненужности хитрить перед проницательностью собеседника.");
        assertEquals(expected, actual, "Ожидаемое не равно фактическому");
        //assertTrue(expected.equals(actual), "Тест не прошел"); - проверка с помощью логического условия, что оно истинно (>=< и т.д.)
        //assertNull(expected); - проверка объекта на то, что он является null
        //assertNotNull(actual); - проверка объекта на то, что он не является null
    }

    @Test
    public void wordWithLetter_Fail(){
        fail("Ошибка заваливания теста");
    }

    @Test
    @Disabled
    public void wordWithLetter_Disabled(){
        System.out.println("Метод проигнорирован");
    }

    @Test
    @Timeout(value = 4, unit = TimeUnit.MILLISECONDS)
    public void wordWithLetter_Timeout(){
        Words words = new Words();
        String expected = "тихими", actual;
        actual = words.WordWithLetter("Княжна Марья сидела одна в своей комнате, прислушиваясь к звукам дома, изредка отворяя дверь, когда проходили мимо, и приглядываясь к тому, что происходило в коридоре. Несколько женщин тихими шагами проходили туда и оттуда, оглядывались на княжну и отворачивались от нее. Она не смела спрашивать, затворяла дверь, возвращалась к себе, и то садилась в свое кресло, то бралась за молитвенник, то становилась на колена пред киотом. К несчастию и удивлению своему, она чувствовала, что молитва не утишала ее волнения. Вдруг дверь ее комнаты тихо отворилась, и на пороге ее показалась повязанная платком ее старая няня Прасковья Савишна, почти никогда, вследствие запрещения князя, не входившая к ней в комнату.");
        assertEquals(expected, actual, "Ожидаемое не равно фактическому");
    }

    @Test
    public void wordWithLetter_Throw(){
        Words words = new Words();
        String expected = "проверки";
        String[] actual = new String[1];


        Throwable thrown = assertThrows(ArrayIndexOutOfBoundsException.class, () -> {
            actual[5] = words.WordWithLetter("Простое предложение для проверки");
        });
        assertEquals("Index 10 out of bounds for length 1", thrown.getMessage());
        assertEquals(expected, actual[0]);
    }
}