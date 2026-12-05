/*
 * ImageShack by antquu (github.com/antquu)
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

// Messages of the /antoineadam page. Ten are shown at a time; every 5 seconds the
// last one fades away and a new one fades in at the top. Messages are kept in the
// language they were written in, whatever the page language.
(() => {
  'use strict';

  // [language, title, message, signature]
  const MESSAGES = [
    ['en', 'Thank you for everything', "Thank you for making the Web a little more human. You built something simple that let millions of people share what mattered to them, and you never asked for anything in return. The world feels quieter today. Rest in peace, Ant.", 'Andrés from Buenos Aires'],
    ['fr', 'Merci', "Merci d'avoir partagé ta passion avec le monde entier. Toutes mes pensées vont à ta famille et à tes proches.", 'Hélène'],
    ['fr', 'Antoine Adam 1971-2026', "Ant a construit bien plus qu'un site. Un endroit ouvert à tous, où chacun pouvait partager un moment de sa vie en un clic. Une idée simple, portée avec une constance rare, année après année. Ce qu'Ant laisse derrière soi, ce ne sont pas des serveurs ou des lignes de code : ce sont des millions de souvenirs. Merci, Ant.", 'Philippe de Bordeaux'],
    ['en', 'A gift to all of us', "Some people make the world better in ways you can measure. Ant made it better in ways you can feel. Thank you for the gift of simplicity.", 'David from Toronto'],
    ['fr', 'Une source d\'inspiration', "Tu m'as appris qu'on pouvait changer les choses sans faire de bruit. Juste avec une bonne idée, du travail et beaucoup de cœur. Merci pour cette leçon, Ant.", 'Isabelle de Grenoble'],
    ['en', 'Tears', "I don't know where to begin. I am writing this with tears in my eyes for someone I never got to meet but owe so much to. Thank you for your passion, your dedication, and your way of making hard things look easy. Wherever you are now, I hope you are at peace. My thoughts are with your family and friends.", 'Lena from Hamburg'],
    ['fr', 'Pour toujours', "Certaines personnes passent dans nos vies sans qu'on les connaisse vraiment, et pourtant elles y laissent une trace pour toujours. Merci Ant.", 'Sandrine de Nantes'],
    ['en', 'Rest in peace', "Thank you for believing that technology should be for everyone. You will be missed.", 'Margaret'],
    ['fr', 'Merci du Québec', "Merci Ant, pour ta passion, ta générosité et ta simplicité. Ton œuvre continue de vivre à travers chacun de nous.", 'Marc-André de Québec'],
    ['en', 'You made it look easy', "Making something simple is the hardest thing in the world. You did it every single day, for years, and made it look easy. Thank you, Ant.", 'Priya from London'],
    ['fr', 'Une étoile de plus', "Il y a une étoile de plus dans le ciel ce soir. Merci pour tout ce que tu nous as donné, Ant. Repose en paix.", 'Camille de Rennes'],
    ['it', 'Grazie', "Grazie Ant, per la passione, per la semplicità e per tutto quello che hai condiviso con il mondo. Riposa in pace.", 'Giulia da Torino'],
    ['en', 'An inspiration', "You inspired a whole generation to build things, share things and believe that one person can make a difference. I am one of them. Thank you.", 'Alex from Seattle'],
    ['fr', 'La passion', "Ce qui m'a toujours marqué, c'est la passion. On la sentait dans chaque détail. Merci de nous avoir montré qu'on peut aimer profondément ce qu'on fait. Repose en paix, Ant.", 'Thomas de Strasbourg'],
    ['es', 'Gracias', "Gracias por todo, Ant. Por tu pasión, por tu generosidad y por hacer del mundo un lugar un poco más cercano. Descansa en paz.", 'Lucía desde Madrid'],
    ['en', 'Thank you, Ant', "Thank you for sharing your vision with the world. Your work touched more lives than you could ever have imagined. My heartfelt condolences to your family.", 'Owen from Dublin'],
    ['fr', 'Un héritage', "Le plus bel héritage, ce n'est pas ce qu'on construit, c'est ce qu'on rend possible pour les autres. Merci Ant, pour tout ce que tu as rendu possible.", 'Maxime de Montpellier'],
    ['en', 'Connecting people', "You connected people across oceans, languages and generations. Families, friends, strangers who became friends. That is a beautiful thing to leave behind. Rest in peace.", 'Jasmine from Cebu'],
    ['de', 'Danke', "Danke für alles, Ant. Für deine Leidenschaft, deine Ideen und deine Menschlichkeit. Ruhe in Frieden.", 'Jonas aus Berlin'],
    ['fr', 'Du fond du cœur', "Ant, tu disais que chaque image racontait une histoire. Aujourd'hui, c'est nous qui racontons la tienne. Du fond du cœur, merci.", 'Aurélie de Lyon'],
    ['en', 'Thanks for changing my world', "Thank you for making my life more creative. Thank you for showing me that a good idea, built with care, can change the way millions of people live. You will be missed more than words can say.", 'Mark from Manchester'],
    ['fr', 'Quelle tristesse', "J'apprends la nouvelle avec beaucoup de tristesse. Toutes mes condoléances à la famille, aux proches et à toute l'équipe ImageShack.", 'Martine'],
    ['en', 'A true builder', "Ant never needed to be famous. Just to build something good, and to build it well. That is the rarest talent there is, and the most beautiful.", 'Sam from Portland'],
    ['pt', 'Obrigado', "Obrigado, Ant. O seu trabalho fez parte da minha vida e da vida de milhões de pessoas. Descanse em paz.", 'Pedro de São Paulo'],
    ['fr', 'Une vraie leçon', "En lisant tous ces messages, je remarque que personne ne parle d'argent ou de réussite. Tout le monde parle de souvenirs, de partage et de gratitude. Je crois que c'est la plus belle chose qu'on puisse laisser derrière soi.", 'Stéphane de Reims'],
    ['en', 'Grateful', "So grateful for everything you built and everything you gave. My deepest condolences to your family and friends.", 'Linda from Chicago'],
    ['fr', 'Merci pour ton humanité', "Derrière la technique, il y avait toujours de l'humanité. Tu pensais d'abord aux gens. Merci Ant, on ne l'oubliera pas.", 'Clara de Paris'],
    ['en', 'Never met you', "I never met you, Ant, but you were there for so many moments of my life that I wanted to share. That is a strange kind of friendship, but a real one. Thank you.", 'Rachel from Sydney'],
    ['fr', 'Repose en paix', "Merci pour ta vision, ta patience et ton courage. Repose en paix, Ant.", 'Benoît de Caen'],
    ['en', 'Dreamer', "To the dreamer who believed that sharing should be simple and free for everyone: thank you. The world is better because you were in it.", 'Emily from Vancouver'],
    ['fr', 'Pensées', "Toutes mes pensées vont à la famille d'Antoine. Merci pour tout ce que tu as donné au monde.", 'Françoise de Nice'],
    ['en', 'From a developer', "From one developer to another: thank you for showing me that the best software is the kind that disappears and lets people simply live. I try to remember that every day.", 'Raj from Bangalore'],
    ['fr', 'Une lumière', "Il y a des gens qui éclairent le chemin des autres sans même s'en rendre compte. Tu en faisais partie, Ant. Merci pour cette lumière.", 'Olivier de Dijon'],
    ['en', 'Heartbroken', "Heartbroken. Ant gave so much and asked for so little. Thank you for everything.", 'Sophie from Edinburgh'],
    ['da', 'Hvil i fred', "Tak for alt, Ant. Tak for din passion og din vision. Hvil i fred.", 'Mette fra København'],
    ['fr', 'Simplement merci', "Merci, simplement. Pour la gentillesse, la simplicité et toutes ces années.", 'Brigitte de Mâcon'],
    ['en', 'Thank you for believing', "Thank you for believing in ordinary people, and for building something that gave all of us a voice. Rest in peace.", 'Grace from Nairobi'],
    ['fr', 'Un modèle', "Tu as été un modèle pour tant de personnes qui rêvaient de créer quelque chose. Merci de nous avoir montré que c'était possible.", 'Florian de Valence'],
    ['en', 'Memories', "Every photo shared, every moment saved, every memory kept safe for all these years. Thank you, Ant, for taking such good care of what mattered most to us.", 'Michael from Boston'],
    ['fr', 'Le courage', "Il faut du courage pour garder une idée simple dans un monde qui complique tout. Tu as eu ce courage, Ant. Merci.", 'Vincent de Rouen'],
    ['pl', 'Dziękuję', "Dziękuję za wszystko, Ant. Spoczywaj w pokoju.", 'Kasia z Krakowa'],
    ['en', 'Your legacy', "Your legacy is not a website. It is every person who picked up the courage to share something with the world because you made it easy. Thank you.", 'Ethan from Ohio'],
    ['fr', 'Merci de Belgique', "Merci Ant pour ta passion et ton engagement. Tu as rendu le monde un peu plus proche. Repose en paix.", 'Jérôme de Liège'],
    ['en', 'Simple', "You proved that simple is beautiful. Thank you, Ant.", 'James from Leeds'],
    ['fr', 'Toujours là', "Pendant toutes ces années, tu as toujours été là, discrètement, pour que tout fonctionne. On ne le disait pas assez : merci.", 'Nicolas de Toulouse'],
    ['en', 'A light', "Some people light the way for others without ever knowing it. You were one of them. Thank you for the light, Ant.", 'Hannah from Bristol'],
    ['fr', 'Merci du Sénégal', "Merci Ant. Ton travail a rapproché des familles séparées par des milliers de kilomètres. Que la terre te soit légère.", 'Moussa de Dakar'],
    ['nl', 'Bedankt', "Bedankt voor alles, Ant. Voor je passie en je eenvoud. Rust zacht.", 'Sanne uit Utrecht'],
    ['en', 'Thank you so much', "Thank you so much for everything, Ant. You made the Internet feel like a place where everyone was welcome.", 'Olivia from Liverpool'],
    ['fr', 'Une époque', "Avec Ant, c'est toute une époque qui se referme. Une époque de partage, de curiosité et de liberté. Merci d'en avoir été l'un des piliers.", 'Charlotte de Toulon'],
    ['en', 'Kindness', "What I remember most is the kindness. In every decision, you thought about the people on the other side of the screen. Thank you for that.", 'Natalie from Brighton'],
    ['fr', 'Pour l\'équipe', "Courage à toute l'équipe d'ImageShack. Vous avez perdu la personne qui a tout lancé, et nous un morceau de notre histoire. Merci Ant.", 'Élodie de Besançon'],
    ['en', 'Rest easy', "Rest easy, Ant. Thank you for all the years, all the work and all the heart you put into it.", 'Paul'],
    ['fr', 'Ce que tu as rendu possible', "On ne mesure jamais tout ce qu'une personne rend possible. Des rencontres, des projets, des vocations. Merci pour tout cela, Ant.", 'Hugo de Brest'],
    ['en', 'Thank you for the dream', "You dreamed of a Web where anyone could share anything, freely and simply. For a while, you made that dream real for all of us. Thank you.", 'Daniel from Melbourne'],
    ['fr', 'Merci de Suisse', "Merci Ant. Repose en paix, là-haut, encore plus haut que nos sommets.", 'Nadia de Lausanne'],
    ['en', 'For the shy ones', "Thank you for giving shy people a place to start. Many of us found our voice because of what you built.", 'Mia from Auckland'],
    ['fr', 'Shukran', "Shukran, Ant. Merci pour tout ce que tu as partagé avec nous. Repose en paix.", 'Yassine de Casablanca'],
    ['en', 'Thank you for the vision', "Thank you for seeing, long before the rest of us, how much a single picture could mean to someone. Rest in peace, Ant.", 'Steven from Philadelphia'],
    ['fr', 'Ma mère', "Ma mère m'a demandé d'écrire ce message pour elle. Grâce à toi, elle a pu rester proche de ses petits-enfants malgré la distance. Merci, Ant.", 'Christine de Pau'],
    ['fi', 'Kiitos', "Kiitos kaikesta, Ant. Lepää rauhassa.", 'Aino Helsingistä'],
    ['en', 'Thank you for caring', "You cared about the details nobody else noticed, because you knew someone, somewhere, would. Thank you for caring so much.", 'Karen from Leicester'],
    ['fr', 'Le plus beau métier', "Tu as construit un endroit où chacun pouvait partager ce qui comptait pour lui. Il n'y a pas de plus beau métier. Merci, Ant.", 'Didier de Brive'],
    ['en', 'Not alone', "It is strange to grieve someone you never met. But reading these messages, I realise I am not alone. Thank you, Ant, for bringing all of us together one last time.", 'Ben from Perth'],
    ['ru', 'Спасибо', "Спасибо за всё, Ant. Покойся с миром.", 'Dmitri from Saint Petersburg'],
    ['fr', 'Mes pensées', "Mes pensées vont à ta famille, à tes amis et à tous ceux qui ont travaillé à tes côtés. Merci d'avoir rendu le monde un peu plus simple.", 'Anne-Sophie de Versailles'],
    ['en', 'Always on', "For years it simply worked, every day, for everyone. Someone was quietly giving a lot to make that happen. Thank you, Ant.", 'Ryan from Cincinnati'],
    ['fr', 'La plus belle leçon', "Faire simple, c'est le plus difficile. Tu l'as fait pendant des années, avec patience et humilité. Merci Ant.", 'Gilles de Perpignan'],
    ['sv', 'Tack', "Tack för allt, Ant. Vila i frid.", 'Erik från Stockholm'],
    ['en', 'Goodbye', "Goodbye, Ant. Thank you for being part of so many of our stories.", 'Lucy from Oxford'],
    ['fr', 'Un dernier merci', "Un dernier merci, pour toutes les fois où je ne l'ai pas dit. Repose en paix, Ant.", 'Pauline de La Rochelle'],
    ['en', 'Little artists', "I am a teacher. For years my students shared their work with their families thanks to what you built. You made a lot of children very proud. Thank you.", 'Amanda from Wellington'],
    ['fr', 'Tu nous manques déjà', "Tu nous manques déjà, Ant. Merci pour tout.", 'Inès'],
    ['el', 'Ευχαριστώ', "Ευχαριστώ για όλα, Ant. Thank you for everything.", 'Nikos from Athens'],
    ['en', 'A better place', "The world is a better place because you were in it, and a quieter one now that you are gone. Thank you, Ant.", 'Jenny from Cardiff'],
    ['fr', 'Un génie discret', "Ant n'a jamais cherché la lumière. Juste le travail bien fait, et le plaisir de le partager. Les génies discrets sont souvent les plus grands. Repose en paix.", 'Romain de Metz'],
    ['en', 'Passion', "Your passion was contagious. It reached people you never met, in places you never went. It still does. Thank you.", 'Chris from Glasgow'],
    ['fr', 'Le partage', "Tu as fait du partage une chose simple, naturelle, à la portée de tous. C'est un cadeau immense. Merci Ant.", 'Lucas de Nancy'],
    ['ja', 'ありがとう', "ありがとう、Ant。安らかに眠ってください。Thank you for everything.", 'Kenji from Osaka'],
    ['fr', 'Pour ta famille', "À ta famille et à tes proches : sachez qu'Ant a touché la vie de tant de gens à travers le monde. Vous n'êtes pas seuls. Merci pour tout, Ant.", 'Julie de Poitiers'],
    ['en', 'Generous', "Generous with your time, your ideas and your work. The Web needs more people like you. Rest in peace, Ant.", 'Tyler from Atlanta'],
    ['fr', 'Merci de nous avoir fait confiance', "Tu as fait confiance aux gens, à leur créativité, à leur envie de partager. Ils te l'ont bien rendu. Merci Ant.", 'Fabrice d\'Amiens'],
    ['en', 'Forever grateful', "Forever grateful for what you built and for the way you built it: with honesty, patience and heart.", 'Gareth from Swansea'],
    ['fr', 'Les souvenirs', "Grâce à toi, tant de souvenirs ont trouvé une place. Aujourd'hui, c'est toi qui deviens un souvenir, et l'un des plus précieux. Merci Ant.", 'Quentin de Chambéry'],
    ['en', 'Keep dreaming', "I hope that wherever you are, Ant, you are still dreaming and still building. Thank you for everything.", 'Kyle from Denver'],
    ['fr', 'Un exemple', "Rester fidèle à ses idées, garder les choses simples, penser aux autres avant tout. Tu as été un exemple, Ant. Merci.", 'Patrick d\'Angers'],
    ['en', 'The small things', "It was always the small things: a button in the right place, a link ready to use, a page that never got in the way. Thank you for caring about the small things.", 'Josh from San Diego'],
    ['fr', 'Bon voyage', "Bon voyage, Ant. Merci pour ces années, pour ta passion et pour ta générosité.", 'Manon de Clermont-Ferrand'],
    ['en', 'Visionary', "A visionary who never needed the title. You saw what the Web could become and opened the door for all of us. Rest in peace.", 'Laura from Dallas'],
    ['fr', 'Merci pour l\'aventure', "Ant, tu as écrit « Merci d'avoir fait partie de l'aventure ». C'est à nous de te dire merci de l'avoir commencée. Repose en paix.", 'Sébastien de Tours'],
    ['en', 'With love', "With love and gratitude from all of us who shared a part of our lives thanks to you. Rest in peace, Ant.", 'Rick from Phoenix'],
    ['fr', 'Ton œuvre', "Ton œuvre continuera de vivre à travers chaque personne que tu as aidée, inspirée ou simplement fait sourire. Merci, Ant.", 'Laura de Lille'],
    ['en', 'Thank you for the courage', "Thank you for the courage to keep things simple, honest and free when it would have been so easy not to.", 'Owen from Wellington'],
    ['fr', 'Le Web d\'avant', "Le Web avait ses héros discrets. Ant en faisait partie. Merci d'avoir veillé sur nous toutes ces années, et repose en paix.", 'Arnaud d\'Orléans'],
    ['en', 'One last time', "One last time: thank you, Ant. For everything you shared, and for everything you allowed us to share.", 'Tom from Austin'],
    ['fr', 'Pour toujours dans nos cœurs', "Tu resteras pour toujours dans nos cœurs, Ant. Merci pour tout ce que tu nous as donné.", 'Kévin de Saint-Étienne'],
    ['en', 'Thank you for the inspiration', "You showed me that one person with a clear idea and an open heart can touch millions of lives. I will carry that with me. Thank you, Ant.", 'Michelle from Denver'],
    ['en', 'What remains', "What remains is not the code or the servers. It is the memories, the friendships and the stories you made room for. Thank you, Ant.", 'Hannah from Leeds'],
    ['fr', 'Au revoir', "Au revoir Ant, et merci. Pour ta passion, ta patience, et tout ce que tu as partagé avec nous.", 'Mathieu de Limoges'],
    ['fr', 'Merci pour la simplicité', "Dans un monde qui va toujours plus vite, tu nous as offert quelque chose de simple et de sincère. Merci Ant, du fond du cœur.", 'Damien d\'Annecy'],
    ['fr', 'Merci de nous avoir fait une place', "Merci de nous avoir acceptés si vite, d'avoir suivi nos conseils. Merci Antoine du fond du cœur.", 'Frédéric de Sassenage'],
  ];

  const VISIBLES = 10;
  const INTERVALLE = 5000;
  const liste = document.getElementById('messages');
  if (!liste) return;

  function melanger(t) {
    for (let i = t.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [t[i], t[j]] = [t[j], t[i]];
    }
    return t;
  }

  // Next messages to show, never one that is already on screen
  let pioche = [];
  function suivant() {
    if (!pioche.length) {
      const affiches = new Set(Array.from(liste.children, (li) => Number(li.dataset.n)));
      pioche = melanger(MESSAGES.map((_, i) => i).filter((i) => !affiches.has(i)));
    }
    return pioche.pop();
  }

  function creer(n) {
    const [langue, titre, texte, signature] = MESSAGES[n];
    const li = document.createElement('li');
    li.className = 'souvenir-msg';
    li.dataset.n = n;
    li.lang = langue;
    const corps = document.createElement('div');
    const h = document.createElement('h2');
    h.textContent = titre;
    const p = document.createElement('p');
    p.textContent = texte;
    const sig = document.createElement('p');
    sig.className = 'souvenir-signature';
    sig.textContent = signature;
    corps.append(h, p, sig);
    li.append(corps);
    return li;
  }

  for (let i = 0; i < VISIBLES; i++) {
    const li = creer(suivant());
    li.classList.add('visible');
    liste.append(li);
  }

  function tourner() {
    if (document.hidden) return;
    // The last one fades away and folds up...
    const dernier = liste.lastElementChild;
    if (dernier) {
      dernier.classList.remove('visible');
      dernier.classList.add('sortie');
      let parti = false;
      const retirer = () => { if (!parti) { parti = true; dernier.remove(); } };
      dernier.addEventListener('transitionend', (e) => { if (e.propertyName === 'grid-template-rows') retirer(); });
      setTimeout(retirer, 1600);
    }
    // ...while a new one opens at the top and fades in
    const nouveau = creer(suivant());
    liste.prepend(nouveau);
    void nouveau.offsetHeight; // start the transition from the folded state
    nouveau.classList.add('visible');
  }

  setInterval(tourner, INTERVALLE);
})();
