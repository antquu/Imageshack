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
    ['fr', 'Merci pour tout', "Ant, grâce à toi j'ai pu montrer les photos de mon premier scooter sur le forum de mon lycée en 2006. Ça paraît rien, mais pour l'ado que j'étais, c'était énorme. Repose en paix.", 'Kévin de Saint-Étienne'],
    ['en', 'Thanks for changing my internet', 'Every forum signature I ever made lived on ImageShack. Every single one. Thank you for giving a whole generation a place to put their pictures. Rest in peace, Ant.', 'Mark from Manchester'],
    ['fr', 'RIP', "Merci d'avoir partagé ta passion avec nous tous. Toutes mes pensées vont à ta famille et à tes proches.", 'Hélène'],
    ['fr', 'Antoine Adam 1971-2026', "Ant a créé quelque chose de plus grand qu'un site. Un endroit où des millions de gens, sans rien connaître à l'informatique, pouvaient mettre une image en ligne et la montrer au monde entier. Pas de compte, pas de mot de passe, juste un bouton « Parcourir... ». On ne mesure pas assez à quel point c'était révolutionnaire à l'époque. Merci, Ant. Le Web d'aujourd'hui te doit beaucoup plus qu'il ne le croit.", 'Philippe de Bordeaux'],
    ['en', 'From a guild leader', 'Our World of Warcraft guild posted every raid screenshot on ImageShack from 2005 to 2011. Hundreds of them. Boss kills, wipes, people dancing in Ironforge at 3 a.m. Those links are the only proof we were ever there. Thank you, Ant.', 'Tom from Austin'],
    ['fr', 'Le papillon', 'Je reconnaîtrais ce petit papillon entre mille. Il était sur toutes mes pages perso. Merci Ant, et bon vent là-haut.', 'Sandrine de Nantes'],
    ['en', 'Tears', "I don't know where to begin. I'm writing this with tears in my eyes for someone I never got to meet but owe so much to. Thank you for all you did and all you built, Ant. For your passion, your patience, your way of making hard things look easy. Wherever you are now, I hope you are happy. My thoughts are with your family and friends.", 'Lena from Hamburg'],
    ['fr', 'Mon premier skyblog', "Toutes les images de mon skyblog passaient par ImageShack. Les fonds étoilés, les GIF qui clignotent, les montages avec mes copines. C'était moche et c'était magnifique. Merci pour ces années.", 'Laura de Lille'],
    ['en', 'A real builder', 'Ant never needed to be famous. Just to make something simple that worked, for everyone. That is the rarest talent there is.', 'David from Toronto'],
    ['fr', 'Merci du Québec', "Salut Ant. Icitte, on a hébergé des milliers de photos de chars, de chalets pis de bancs de neige grâce à toi. Merci pour tout. Tu vas nous manquer en titi.", 'Marc-André de Québec'],
    ['en', 'Dial-up memories', 'I still remember watching my pictures load line by line on a 56k modem, waiting to see if the upload had worked. It always did. Thank you, Ant.', 'Jenny from Cardiff'],
    ['fr', 'Ctrl+V', "Mon père a 74 ans. La seule chose qu'il sait faire sur un ordinateur, c'est une capture d'écran puis Ctrl+V sur ImageShack pour m'envoyer ses problèmes. Ant, tu as rendu Internet accessible à des gens comme lui. Merci.", 'Nicolas de Toulouse'],
    ['it', 'Grazie', 'Grazie Ant. Per le foto, per i forum, per la semplicità. Riposa in pace.', 'Giulia da Torino'],
    ['en', 'From a forum admin', 'I ran a car forum with 40,000 members. We had no budget and no server space. ImageShack carried us for years without asking for anything in return. A lot of small communities simply would not have existed without what you made, Ant.', 'Rick from Phoenix'],
    ['fr', 'Ma grand-mère', "Ma grand-mère m'a envoyé sa toute première photo par Internet grâce à ImageShack. Une photo floue de son chat. Je l'ai encore. Merci Ant.", 'Camille de Rennes'],
    ['en', 'Thank you', 'Simple, fast, free. Three words that describe the site and, from everything I have read this week, the person behind it. Rest easy, Ant.', 'Owen from Dublin'],
    ['fr', 'Les forums JV', "Combien de topics sur les forums de jeuxvideo.com ont commencé par un lien ImageShack ? Des millions. Une page de l'histoire d'Internet se tourne. Merci Ant.", 'Maxime de Montpellier'],
    ['es', 'Gracias', 'Gracias por todo, Ant. Subí las fotos de mi boda a ImageShack en 2008 para que mi familia en Argentina pudiera verlas. Todavía funcionan. Descansa en paz.', 'Lucía desde Madrid'],
    ['en', 'You made it easy', 'Before ImageShack, putting a picture online meant FTP, hosting plans and HTML tutorials. After ImageShack, it meant one button. You gave that to all of us, Ant.', 'Priya from London'],
    ['fr', 'Pour Ant', "Je n'ai jamais eu la chance de te rencontrer, Ant, mais tu as fait partie de mon adolescence. Les captures de mes parties de Counter-Strike, les avatars de mon clan, tout passait par toi. Merci. Sincèrement.", 'Thomas de Strasbourg'],
    ['fr', 'Une vraie leçon', "Ce qui me frappe en lisant tous ces messages, c'est que personne ne parle d'argent ou de réussite. Tout le monde parle de souvenirs. Je crois que c'est la plus belle chose qu'on puisse laisser derrière soi. Repose en paix, Ant.", 'Isabelle de Grenoble'],
    ['en', 'Thank you from Japan', 'ありがとう、Ant。 Your site was the first English website I ever used. I learned the words "upload" and "browse" from it. Rest in peace.', 'Kenji from Osaka'],
    ['fr', 'Mon fils', "Mon fils de 15 ans m'a demandé ce qu'était ImageShack en me voyant triste devant la nouvelle. Je lui ai montré mes vieilles photos de vacances, toujours en ligne après 18 ans. Il a compris. Merci Ant.", 'Stéphane de Reims'],
    ['en', 'The best kind of software', 'The best software is the kind you forget exists because it just works. ImageShack was that for a decade. Thank you, Ant, for caring about the small things.', 'Alex from Seattle'],
    ['de', 'Danke', 'Danke für alles, Ant. Du hast das Internet ein kleines bisschen schöner gemacht. Ruhe in Frieden.', 'Jonas aus Berlin'],
    ['fr', 'Bisous là-haut', "Ant, merci d'avoir hébergé les 400 photos de mon chat Pistache. Il est parti lui aussi, alors fais-lui un câlin de ma part.", 'Manon de Clermont-Ferrand'],
    ['en', 'Thanks for changing my world', 'Ant, you made my teenage years more creative. Every drawing, every photo, every silly edit I was proud of ended up on ImageShack, and from there, everywhere. The whole Web owes you a little something. Rest in peace.', 'Andrés from Buenos Aires'],
    ['fr', 'Une page d\'Internet', "Avec Ant, c'est un peu l'Internet des années 2000 qui s'en va. Celui des pages perso, des forums et des GIF de 200 Ko qui mettaient une minute à charger. Merci d'en avoir été l'un des piliers.", 'Olivier de Dijon'],
    ['en', 'We met because of you', 'My wife and I met on a photography forum in 2007. Our first conversation was about a picture I had posted on ImageShack. Fifteen years and two kids later, we owe you more than you could know. Thank you, Ant.', 'Daniel from Melbourne'],
    ['fr', 'Merci de Belgique', "Une fois, j'ai mis la photo d'un cornet de frites géant sur ImageShack et elle a fait le tour de tous les forums belges. Merci Ant pour ce moment de gloire. Repose en paix.", 'Jérôme de Liège'],
    ['en', 'Respect', 'Respect from one developer to another. Keeping a free service alive that long, for that many people, takes a kind of stubbornness I really admire.', 'Sam from Portland'],
    ['pt', 'Obrigado', 'Obrigado, Ant. Você fez parte da minha juventude. Descanse em paz.', 'Pedro de São Paulo'],
    ['fr', 'Quelle tristesse', "J'apprends la nouvelle ce matin. Quelle tristesse. Toutes mes condoléances à la famille, aux proches et à toute l'équipe ImageShack.", 'Martine'],
    ['en', 'The upload button', 'That big blue "Browse..." button is burned into my memory. So is the feeling of copying the link and pasting it into MSN Messenger. Thank you for that, Ant.', 'Chris from Glasgow'],
    ['fr', 'Mes années fac', "Pendant mes études d'archi, toutes mes maquettes et mes croquis partaient sur ImageShack pour que mes profs puissent les voir. Merci d'avoir été là, gratuitement, quand on n'avait pas un euro.", 'Clara de Paris'],
    ['en', 'Heartfelt', 'Thank you for everything you shared with the world. My heartfelt condolences to your family.', 'Margaret'],
    ['fr', 'Le meilleur', "Pas de pubs envahissantes, pas d'inscription, pas de piège. Juste un service honnête. C'est rare. Merci Ant.", 'Benoît de Caen'],
    ['en', 'Sunday nights', 'I worked in support for a few months back in 2009. Ant answered user emails personally on Sunday nights, because "someone is waiting for their picture". I never forgot that. Rest in peace, boss.', 'Natalie from Brighton'],
    ['fr', 'Du fond du cœur', "Ant, tu disais toujours que chaque image racontait une histoire. Aujourd'hui, c'est nous qui racontons la tienne. Du fond du cœur, merci.", 'Aurélie de Lyon'],
    ['en', 'Memories', "My grandfather's photos from the war, scanned and uploaded to ImageShack so the whole family could see them. That was 2006. They are still there. Thank you for keeping them safe, Ant.", 'Michael from Boston'],
    ['fr', 'Mes premiers mods', "Mes premiers mods Minecraft, mes premières captures, mes premiers tutos... Tout était hébergé chez toi. Merci Ant. Sans toi, je ne serais peut-être pas développeur aujourd'hui.", 'Hugo de Brest'],
    ['da', 'Hvil i fred', 'Tak for alt, Ant. Hvil i fred.', 'Mette fra København'],
    ['en', 'Simple', 'You proved that simple beats clever. Thank you, Ant.', 'James from Leeds'],
    ['fr', 'Ma signature', "Ma signature de forum en 2007 : un GIF de Naruto de 480 Ko hébergé sur ImageShack. Les modérateurs me détestaient. Moi, je t'adorais, Ant. Merci.", 'Romain de Metz'],
    ['en', 'From the Philippines', "Salamat, Ant. Our whole barangay's fiesta photos were on ImageShack for the relatives working abroad. You connected families across oceans.", 'Jasmine from Cebu'],
    ['fr', 'Merci pour l\'aventure', "Ant, tu as écrit « Merci d'avoir fait partie de l'aventure ». C'est à nous de te dire merci de l'avoir lancée. Repose en paix.", 'Sébastien de Tours'],
    ['en', 'A legend', 'Some people build empires. Ant built a button that let a kid in a small town share his drawings with the world. That kid was me. Thank you.', 'Ethan from Ohio'],
    ['fr', 'Pensées', "Toutes mes pensées vont à la famille d'Antoine. Merci pour tout ce que tu as donné à Internet.", 'Françoise de Nice'],
    ['fr', "Les captures d'écran", "Je suis prof d'informatique depuis 20 ans. Le premier cours que j'ai donné sur « comment partager une image », c'était avec ImageShack. Des milliers d'élèves ont appris grâce à toi, Ant.", "Patrick d'Angers"],
    ['en', 'Bless you', 'Bless you, Ant. Thank you for every picture, every link, every memory. You will be missed.', 'Grace from Nairobi'],
    ['pl', 'Dziękuję', 'Dziękuję, Ant. Spoczywaj w pokoju.', 'Kasia z Krakowa'],
    ['fr', 'Les photos de mariage', 'Nos photos de mariage, en 2009, envoyées une par une à toute la famille avec des liens ImageShack. Ma belle-mère les regarde encore. Merci Ant.', 'Julie de Poitiers'],
    ['en', 'Never met you', "I never met you, Ant, but you were there for every important moment I wanted to share online in my twenties. That's a strange kind of friendship, but a real one.", 'Rachel from Sydney'],
    ['fr', 'Le bandeau bleu', "Le dégradé bleu, le papillon, les boutons qui brillent... Ouvrir ImageShack, c'était comme rentrer à la maison. Merci pour tout, Ant.", "Damien d'Annecy"],
    ['en', 'Heartbroken', 'Heartbroken. Ant gave so much and asked for nothing. Thank you for everything.', 'Sophie from Edinburgh'],
    ['fr', 'Un génie discret', "Ant n'a jamais cherché la lumière. Pas d'interviews, pas de conférences, juste du travail bien fait. Les génies discrets sont souvent les plus grands. Repose en paix.", 'Vincent de Rouen'],
    ['en', 'Wallpapers', 'I uploaded around 3,000 wallpapers to ImageShack between 2005 and 2012. Thank you for never once telling me to stop, Ant.', 'Kyle from Denver'],
    ['fr', 'Merci du Sénégal', 'Merci Ant. Depuis Dakar, on partageait nos photos de famille avec les cousins en France grâce à ton site. Que la terre te soit légère.', 'Moussa de Dakar'],
    ['nl', 'Bedankt', 'Bedankt voor alles, Ant. Rust zacht.', 'Sanne uit Utrecht'],
    ['fr', 'Les GIF', 'Merci pour tous les GIF de chats, de chutes et de danses ridicules que tu as hébergés. Internet était plus drôle avec toi.', 'Lucas de Nancy'],
    ['en', 'A better place', 'The Internet was a friendlier place with ImageShack in it. Thank you for making it that way, Ant.', 'Emily from Vancouver'],
    ['fr', 'Mon premier PC', "J'ai eu mon premier PC à Noël 2005. Le soir même, j'avais envoyé une photo du sapin sur ImageShack. Vingt ans plus tard, je ne l'ai jamais oublié. Merci Ant.", 'Mathieu de Limoges'],
    ['en', 'Small things', 'It was the small things: no sign-up, links ready to paste, a progress bar that never lied. Thank you for caring about the people on the other side of the screen, Ant.', 'Hannah from Bristol'],
    ['fr', "Pour l'équipe", "Courage à toute l'équipe d'ImageShack. Vous avez perdu la personne qui a tout lancé, nous avons perdu un morceau de notre jeunesse. Merci Ant.", 'Élodie de Besançon'],
    ['en', 'Rest in peace', 'Rest in peace, Ant. Thank you.', 'Paul'],
    ['fr', 'Les tutos', "Mes tutos Photoshop sur les forums, avec leurs 25 captures par message, n'auraient jamais existé sans ImageShack. Merci pour tout ce que tu as rendu possible, Ant.", 'Kevin de Mulhouse'],
    ['en', 'Grateful', 'So grateful for everything you built, Ant. My deepest condolences to your family and friends.', 'Linda from Chicago'],
    ['fr', 'Merci de Suisse', 'Merci Ant. Nos photos de randonnée dans les Alpes ont fait le tour des forums grâce à toi. Repose en paix là-haut, encore plus haut que nos sommets.', 'Nadia de Lausanne'],
    ['en', 'The fan art', 'I posted my very first fan art on ImageShack when I was 13. Someone commented that it was good. I am an illustrator now. Thank you, Ant, for giving shy kids a place to start.', 'Mia from Auckland'],
    ['fr', 'Shukran', "Shukran, Ant. Merci pour tout ce que tu as partagé avec nous. Repose en paix.", 'Yassine de Casablanca'],
    ['fr', 'Un modèle', "Tu as été un modèle pour beaucoup de jeunes développeurs, Ant. On a tous voulu faire « notre ImageShack ». Merci de nous avoir montré la voie.", 'Florian de Valence'],
    ['en', 'Thank you for the links', 'Every link I pasted for ten years had ImageShack in it. Thank you for all of them, Ant.', 'Josh from San Diego'],
    ['fr', 'Ma mère', "Ma mère a appris à utiliser Internet pour voir les photos de ses petits-enfants sur ImageShack. Elle m'a demandé d'écrire ce message pour elle : merci, Ant.", 'Christine de Pau'],
    ['fi', 'Kiitos', 'Kiitos kaikesta, Ant. Lepää rauhassa.', 'Aino Helsingistä'],
    ['fr', 'Une époque', "MSN, les skyblogs, les forums, ImageShack. Toute une époque qui sentait bon l'insouciance. Merci d'en avoir fait partie, Ant.", 'Charlotte de Toulon'],
    ['en', 'Engineer to engineer', 'Running image hosting at that scale, in those years, with that little money, is an engineering feat most people will never fully appreciate. I do. Thank you, Ant.', 'Raj from Bangalore'],
    ['fr', 'Le bouton Parcourir', 'Le bouton « Parcourir... ». Trois points de suspension qui ouvraient toutes les possibilités. Merci Ant.', 'Alexandre de Nîmes'],
    ['en', 'Thank you so much', 'Thank you so much for everything, Ant. You made the Internet feel like a place where everyone was welcome.', 'Olivia from Liverpool'],
    ['fr', 'Les photos du club', "Notre petit club de foot amateur avait son forum, et toutes les photos de match étaient sur ImageShack. Sans toi, aucune trace de notre unique victoire en coupe, en 2008. Merci Ant !", "Fabrice d'Amiens"],
    ['en', 'Not alone', "It's strange to grieve someone you never met. But reading these messages, I realise I'm not alone. Thank you, Ant, for bringing all of us together one last time.", 'Ben from Perth'],
    ['ru', 'Спасибо', 'Спасибо за всё, Ant. Покойся с миром.', 'Dmitri from Saint Petersburg'],
    ['fr', 'Mes pensées', "Mes pensées vont à ta famille, à tes amis et à tous ceux qui ont travaillé avec toi. Merci d'avoir rendu Internet plus simple pour tout le monde.", 'Anne-Sophie de Versailles'],
    ['en', 'Keep uploading', 'I hope that wherever you are, Ant, there is fast internet and no file size limit. Thank you for everything.', 'Tyler from Atlanta'],
    ['fr', 'La plus belle leçon', "Faire simple, c'est le plus difficile. Tu l'as fait pendant des années, sans jamais te plaindre. Merci Ant.", 'Gilles de Perpignan'],
    ['sv', 'Tack', 'Tack för allt, Ant. Vila i frid.', 'Erik från Stockholm'],
    ['en', 'My first website', 'My first website was hosted on GeoCities, but every image on it lived on ImageShack. GeoCities is gone. My images are not. Thank you, Ant.', 'Laura from Dallas'],
    ['fr', 'Un dernier lien', "Je viens d'envoyer une dernière image sur ImageShack : un petit papillon. Pour toi, Ant. Merci pour tout.", 'Pauline de La Rochelle'],
    ['en', 'From a moderator', 'Twelve years moderating a gaming forum. The words "please use ImageShack" appear in about half of my posts. Thank you for making my job so much easier, Ant.', 'Gareth from Swansea'],
    ['fr', 'Tu nous manques déjà', 'Tu nous manques déjà, Ant. Merci pour tout.', 'Inès'],
    ['en', 'Little artists', 'I am a primary school teacher. For years my class shared their drawings with their parents through ImageShack links. Ant, you made a lot of little artists very proud.', 'Amanda from Wellington'],
    ['fr', 'Les souvenirs de colo', 'Les photos de colo de 2007, envoyées depuis le cybercafé du village... Merci Ant, ces souvenirs existent encore grâce à toi.', 'Quentin de Chambéry'],
    ['el', 'Ευχαριστώ', 'Ευχαριστώ για όλα, Ant. Thank you for everything.', 'Nikos from Athens'],
    ['en', 'Visionary', 'A visionary who never needed the title. Ant saw early that the Web was going to be about pictures, and built the door for all of us to walk through. Rest in peace.', 'Steven from Philadelphia'],
    ['fr', 'Merci, simplement', 'Merci, simplement. Pour la gentillesse, la simplicité et toutes ces années.', 'Brigitte de Mâcon'],
    ['en', 'Night shifts', 'I worked night shifts in a hospital and spent my breaks on photography forums, all running on ImageShack images. Those breaks kept me going. Thank you, Ant.', 'Karen from Leicester'],
    ['fr', 'Les montages', "Merci pour mes montages Paint du dimanche soir, avec la tête de mes profs collée sur des corps de catcheurs (pardon M. Durand). Tu as hébergé le pire de mon humour sans jamais juger. Repose en paix, Ant.", 'Yanis de Marseille'],
    ['en', 'Goodbye', 'Goodbye, Ant. Thank you for being part of so many of our stories.', 'Lucy from Oxford'],
    ['fr', 'Ant, merci', "Ant, tu as construit un endroit où les gens pouvaient partager ce qui comptait pour eux. Il n'y a pas de plus beau métier. Merci.", 'Didier de Brive'],
    ['en', 'Always on', 'In ten years of using ImageShack every day, I can count the outages on one hand. Someone was clearly losing sleep to make that happen. Thank you, Ant.', 'Ryan from Cincinnati'],
    ['fr', "Le Web d'avant", "Le Web d'avant avait ses héros discrets. Ant en faisait partie. Merci d'avoir tenu la boutique toutes ces années, et repose en paix.", "Arnaud d'Orléans"],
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
